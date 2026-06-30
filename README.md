# C# WinForm 聊天软件

这是一个基于 .NET 8 WinForms 的局域网聊天软件，包含服务端、客户端和共享协议库。项目支持用户注册登录、好友申请、私聊、群聊、离线消息、图片/文件发送、表情收藏与在线用户查看。

## 项目结构

| 路径 | 说明 |
| --- | --- |
| `ChatSoftware.sln` | Visual Studio 解决方案 |
| `CSClient/` | WinForms 客户端，负责登录、好友/群聊管理、聊天窗口、附件和表情交互 |
| `CSServer/` | WinForms 服务端控制台，负责监听 TCP 连接、业务处理和数据库访问 |
| `SharedLibrary/` | 客户端和服务端共享的通信协议、DTO 和二进制封包逻辑 |
| `CSServer/Data/` | 服务端数据目录，包含 SQL Server LocalDB 数据库文件和上传附件目录 |

## 运行环境

- Windows
- .NET SDK 8.0 或更高版本
- SQL Server LocalDB，默认实例名为 `(LocalDB)\MSSQLLocalDB`
- Visual Studio 2022 或命令行 `dotnet` 工具

## 构建

```powershell
dotnet restore .\ChatSoftware.sln
dotnet build .\ChatSoftware.sln
```

## 启动方式

1. 启动 `CSServer` 项目。
2. 在服务端窗口选择监听 IP，默认端口为 `9000`，点击启动。
3. 启动 `CSClient` 项目。
4. 客户端默认先打开测试窗体，可点击“打开一个登录窗体”来创建登录窗口。
5. 在登录窗口填写服务端 IP、端口、账号和密码；没有账号时先注册。

## 功能概览

- 注册、登录和在线状态维护
- 在线用户列表、好友申请、同意/拒绝好友申请
- 私聊和群聊
- 创建群聊、邀请好友入群
- 文本、图片、普通文件、表情消息发送
- 图片/表情预览，文件双击下载
- 离线消息保存和用户上线后推送
- 服务端在线用户监控和运行日志

## 数据保存位置

服务端使用 SQL Server LocalDB 数据库，默认数据库名为 `ChatSoftwareServer`。项目启动时会解析数据目录：

1. 从服务端程序运行目录 `AppContext.BaseDirectory` 开始向上查找。
2. 找到 `CSServer.csproj` 后使用 `CSServer/Data`。
3. 如果发布后的目录中找不到项目文件，则使用程序目录下的 `Data`。

在当前源码运行场景下，数据库文件为：

- `CSServer/Data/Server.mdf`
- `CSServer/Data/Server_log.ldf`

附件文件保存到：

- `CSServer/Data/Uploads/yyyyMMdd/`

数据库只保存附件元数据和服务端文件路径，附件二进制内容保存在 `Uploads` 目录。

## 数据库说明

当前项目没有 EF Core migrations，也没有在启动时自动建库建表；表结构保存在随项目提供的 `Server.mdf` 中。数据库通过 `Microsoft.EntityFrameworkCore.SqlServer` 访问，连接字符串由服务端运行时构造：

```text
Data Source=(LocalDB)\MSSQLLocalDB;
Initial Catalog=ChatSoftwareServer;
AttachDbFilename=<解析后的 Data\Server.mdf>;
Integrated Security=True;
Connect Timeout=30
```

业务表包括：

- `Users`：用户、密码哈希、昵称、在线状态
- `FriendRelations`：已建立的好友关系
- `FriendRequests`：好友申请
- `Groups`：群聊信息
- `GroupMembers`：群成员关系
- `ChatMessages`：聊天消息
- `FileRecords`：文件/图片/表情附件记录
- `OfflineMessages`：离线消息投递记录

## 为什么删除 Data/Server.mdf 后数据仍然可以访问

SQL Server LocalDB 会把 MDF 附加为数据库。这个项目的连接字符串同时指定了固定库名 `Initial Catalog=ChatSoftwareServer` 和 `AttachDbFilename=...Server.mdf`。

当 LocalDB 中已经存在名为 `ChatSoftwareServer` 的附加数据库时，后续连接会优先进入这个已注册的数据库。即使你删除了当前目录下某个 `Data/Server.mdf`，LocalDB 仍可能连接到之前附加过的同名数据库，或者继续持有旧数据库文件的句柄。因此实际访问的数据不一定来自刚刚删除的那个文件。

可用下面的命令检查 LocalDB 当前使用的物理文件：

```powershell
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -E -d master -W -Q "SELECT DB_NAME(database_id) AS database_name, type_desc, physical_name FROM sys.master_files WHERE DB_NAME(database_id)=N'ChatSoftwareServer';"
```

本仓库已将 `ChatSoftwareServer` 重新附加到当前项目的 `CSServer/Data/Server.mdf`，并已清空业务表数据但保留表结构。

