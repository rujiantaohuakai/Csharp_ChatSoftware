# C# WinForms 聊天软件

这是一个基于 .NET 8 WinForms 的局域网聊天软件示例，包含客户端、服务端和共享协议库。项目实现了用户注册登录、好友管理、私聊、群聊、离线消息、图片与文件发送、表情收藏以及在线用户查看等功能。

## 项目结构

| 路径 | 说明 |
| --- | --- |
| `ChatSoftware.sln` | Visual Studio 解决方案 |
| `CSClient/` | WinForms 客户端，负责登录注册、好友与群聊管理、聊天窗口、附件和表情交互 |
| `CSServer/` | WinForms 服务端控制台，负责 TCP 监听、客户端会话管理、业务处理和数据访问 |
| `SharedLibrary/` | 客户端和服务端共享的通信协议、DTO 与二进制封包逻辑 |
| `CSServer/Data/` | 服务端数据目录，包含 LocalDB 数据库文件和上传附件目录 |

## 运行环境

- Windows
- .NET SDK 8.0 或更高版本
- SQL Server LocalDB，默认实例为 `(LocalDB)\MSSQLLocalDB`
- Visual Studio 2022 或命令行 `dotnet` 工具

## 构建

```powershell
dotnet restore .\ChatSoftware.sln
dotnet build .\ChatSoftware.sln
```

## 启动方式

1. 启动 `CSServer` 项目。
2. 在服务端窗口选择监听 IP 和端口，默认端口为 `9000`。
3. 点击服务端窗口中的启动按钮。
4. 启动 `CSClient` 项目。
5. 在客户端测试窗口中打开登录窗口，填写服务端 IP、端口、账号和密码。
6. 没有账号时，可先通过注册窗口创建账号。

## 功能概览

- 用户注册、登录和在线状态维护
- 在线用户列表和好友申请处理
- 私聊、群聊、创建群聊和邀请成员入群
- 文本、图片、普通文件和表情消息发送
- 图片与表情预览、文件下载
- 离线消息保存和用户上线后推送
- 服务端在线用户监控和运行日志

## 数据与文件

服务端使用 SQL Server LocalDB 保存业务数据，默认数据库名为 `ChatSoftwareServer`。运行时会根据服务端程序位置解析数据目录：

1. 从服务端程序运行目录 `AppContext.BaseDirectory` 开始向上查找。
2. 找到 `CSServer.csproj` 后使用 `CSServer/Data`。
3. 发布目录中找不到项目文件时，使用程序目录下的 `Data`。

源码运行场景下，数据库文件位于：

- `CSServer/Data/Server.mdf`
- `CSServer/Data/Server_log.ldf`

附件文件保存到：

- `CSServer/Data/Uploads/yyyyMMdd/`

数据库保存用户、好友关系、群聊、消息、附件元数据和离线投递记录。附件二进制内容保存在 `Uploads` 目录中，数据库中保存对应的服务端文件路径。

## 主要数据表

| 表 | 说明 |
| --- | --- |
| `Users` | 用户账号、密码哈希、昵称和在线状态 |
| `FriendRelations` | 已建立的好友关系 |
| `FriendRequests` | 好友申请记录 |
| `Groups` | 群聊信息 |
| `GroupMembers` | 群成员关系 |
| `ChatMessages` | 聊天消息 |
| `FileRecords` | 文件、图片和表情附件记录 |
| `OfflineMessages` | 离线消息投递记录 |

## 说明

本项目面向局域网聊天场景，服务端和客户端通过 TCP 长连接通信。服务端负责统一处理登录、联系人、群聊、消息投递和附件保存等业务逻辑，客户端负责界面交互和服务端推送展示。
