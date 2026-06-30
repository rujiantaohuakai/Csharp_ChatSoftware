# 设计说明

## 总体架构

系统由三个项目组成：

- `CSClient`：WinForms 客户端，负责用户界面、输入校验、聊天窗口、附件选择、表情管理和服务端推送处理。
- `CSServer`：WinForms 服务端控制台，负责 TCP 监听、客户端会话管理、业务规则处理和数据持久化。
- `SharedLibrary`：共享协议库，定义通信包、请求/响应 DTO、推送类型和二进制收发逻辑。

整体通信模型为客户端主动请求、服务端响应，并辅以服务端推送。客户端业务操作通过 `ChatClient` 封装成请求；服务端 `ChatServer` 根据包类型分发到注册、登录、好友、群聊、消息和文件处理逻辑。

## 通信协议

底层通信使用 TCP 长连接。每个数据包由 4 字节网络序长度头和 `DataContractSerializer` 序列化后的 `ChatPacket` 组成。

`ChatPacket` 字段：

- `Type`：请求、响应或推送类型。
- `Payload`：请求或响应内容。
- `Error`：错误响应消息。

响应类型：

- `OK`：请求成功。
- `ERR`：请求失败，错误信息保存在 `Error` 字段中。

主要请求类型：

- `auth.register`：注册
- `auth.login`：登录
- `app.refresh`：刷新应用快照
- `friend.add`：发送好友申请
- `friend.handle-request`：处理好友申请
- `group.create`：创建群聊
- `group.invite`：邀请成员入群
- `message.send`：发送消息
- `message.history`：读取聊天历史
- `file.download`：下载附件

主要推送类型：

- `push.message-received`：收到新消息
- `push.friend-request-received`：收到好友申请
- `push.snapshot-changed`：联系人或群聊数据变化
- `push.system-notice`：系统通知

客户端使用单独的接收循环区分普通响应和 `push.` 开头的推送。普通请求由 `_requestLock` 串行化，避免多个请求同时等待响应时发生错配。

## 客户端设计

客户端入口为 `Program.Main`，当前启动 `TestForm`，用于打开多个登录窗口并模拟多用户会话。

主要窗体：

- `LoginForm`：连接服务端并登录。
- `RegisterForm`：连接服务端并注册账号。
- `MainForm`：显示个人信息、好友、在线用户、群聊和好友申请。
- `ChatForm`：私聊/群聊窗口，负责文本、图片、文件、表情发送和历史消息显示。
- `CreateGroupForm`：选择好友创建群聊。
- `SelectUserForm`：选择用户，当前用于邀请群成员。
- `EmojiPickerForm`：管理本地表情图片，表情目录位于 `%APPDATA%/ChatSoftware/Emojis`。

`ChatClient` 封装网络访问，对外提供注册、登录、刷新、加好友、建群、发消息、取历史和下载文件等异步方法。服务端推送通过事件传递给主界面和聊天窗口。

## 服务端设计

服务端入口为 `ServerControlPanelForm`，窗口提供：

- IPv4 地址选择
- 端口选择，默认 `9000`
- 启动/停止服务
- 在线用户列表
- 运行日志

`ChatServer` 使用 `TcpListener` 监听连接。每个 TCP 客户端由一个 `ClientSession` 管理，包含网络流、发送锁和当前登录用户 ID。在线用户保存在 `ConcurrentDictionary<int, ClientSession>` 中。

数据库访问通过 EF Core 的 `ChatDbContext` 完成。服务端使用 `_dbGate` 串行化数据库操作，以便在 WinForms 示例项目中统一管理对 LocalDB 的访问。

## 数据库设计

数据库使用 SQL Server LocalDB，默认数据库名为 `ChatSoftwareServer`。物理文件默认位于 `CSServer/Data/Server.mdf` 和 `CSServer/Data/Server_log.ldf`。

表结构由 `ChatDbContext.OnModelCreating` 映射：

| 表 | 用途 | 关键字段 |
| --- | --- | --- |
| `Users` | 用户账号 | `UserId`, `Account`, `PasswordHash`, `NickName`, `IsOnline`, `RegisterTime` |
| `FriendRelations` | 好友关系 | `RelationId`, `UserId`, `FriendUserId`, `Status`, `AddTime` |
| `FriendRequests` | 好友申请 | `RequestId`, `SenderId`, `ReceiverId`, `Status`, `RequestTime` |
| `Groups` | 群聊 | `GroupId`, `GroupName`, `CreatorId`, `Status`, `CreateTime` |
| `GroupMembers` | 群成员 | `GroupMemberId`, `GroupId`, `UserId`, `Role`, `JoinTime` |
| `ChatMessages` | 消息 | `MessageId`, `SenderId`, `TargetId`, `IsGroupMessage`, `MessageType`, `Content`, `SendTime`, `Status` |
| `FileRecords` | 附件元数据 | `FileRecordId`, `ChatMessageId`, `FileName`, `FileType`, `FileSize`, `FilePath` |
| `OfflineMessages` | 离线投递 | `OfflineMessageId`, `ReceiverId`, `MessageId`, `IsPushed`, `SaveTime` |

模型定义了主键、唯一索引和普通索引。业务完整性由服务端逻辑和数据库约束共同维护。

## 数据流

### 注册和登录

1. 客户端连接服务端 TCP 地址。
2. 注册时发送账号、密码和昵称，服务端检查账号唯一性。
3. 密码使用 SHA-256 哈希后保存到 `Users.PasswordHash`。
4. 登录时校验密码，设置用户在线状态。
5. 服务端返回 `LoginResponse`，其中包含用户信息和 `AppSnapshot`。

### 好友关系

1. 用户从在线列表选择目标用户并发送好友申请。
2. 服务端写入 `FriendRequests`，目标在线时发送推送。
3. 目标用户同意后，服务端写入双向 `FriendRelations`。
4. 双方收到快照更新推送后刷新联系人列表。

### 群聊

1. 用户从好友列表选择成员并创建群聊。
2. 服务端写入 `Groups` 和 `GroupMembers`。
3. 群成员收到快照更新推送后刷新群聊列表。
4. 群主或成员可继续邀请好友加入群聊。

### 聊天消息

1. 客户端发送 `SendMessageRequest`，指定目标 ID、是否群聊、消息类型和内容。
2. 服务端检查私聊好友关系或群成员身份。
3. 服务端写入 `ChatMessages`。
4. 如果消息包含附件，文件保存到 `CSServer/Data/Uploads/yyyyMMdd/`，元数据写入 `FileRecords`。
5. 在线接收者立即收到推送；离线接收者写入 `OfflineMessages`。
6. 离线用户下次登录后，服务端推送未投递消息并标记为已推送。

## 文件与附件

图片、普通文件和表情都按照附件消息处理。客户端负责选择文件并发送文件名、类型、大小和内容；服务端负责保存附件文件，并将附件元数据与聊天消息关联。

附件保存目录按日期划分：

```text
CSServer/Data/Uploads/yyyyMMdd/
```

客户端下载附件时通过 `file.download` 请求获取文件内容，并根据消息类型进行预览或保存。
