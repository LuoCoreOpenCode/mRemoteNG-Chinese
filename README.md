<p align="center">
  <img width="450" src="https://github.com/mRemoteNG/mRemoteNG/blob/mRemoteNGProjectFiles/Header_dark.png">
</p>

<p align="center">
  <b>mRemoteNG-Chinese</b> — 基于 <a href="https://github.com/mRemoteNG/mRemoteNG">mRemoteNG</a> 的增强分支，修复了原版大量崩溃与 UI 问题，<br>提供完整简体中文支持，并集成多项企业级功能。
</p>

<p align="center">
  <a href="https://github.com/mRemoteNG/mRemoteNG">
    <img alt="基于 mRemoteNG" src="https://img.shields.io/badge/基于-mRemoteNG_1.78.2-blue?style=flat-square">
  </a>
  <img alt=".NET 10.0" src="https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square">
  <img alt="Platform" src="https://img.shields.io/badge/平台-x64%20|%20ARM64-important?style=flat-square">
  <img alt="License" src="https://img.shields.io/github/license/mremoteng/mremoteng?label=开源协议&style=flat-square">
</p>

---

## 📌 与原版的区别

mRemoteNG 原版 ([v1.76.20](https://github.com/mRemoteNG/mRemoteNG/releases/tag/v1.76.20)) 自 2019 年发布后长期未更新正式版，存在以下已知问题：

| 问题 | 原版 mRemoteNG | 本分支 (mRemoteNG-Chinese) |
|------|---------------|--------------------------|
| **启动时密码对话框被启动画面遮挡** | ✅ 存在 [#2850] | ✅ 已修复 |
| **选项窗口控件布局错位** | ✅ 存在 [#2842] | ✅ 已修复 |
| **SSH 快速连接异常崩溃** | ✅ 存在 [#2668] | ✅ 已修复 |
| **HTTP/HTTPS 协议用户名缺失** | ✅ 存在 [#2855] | ✅ 已修复 |
| **VNC 断开时引用异常** | ✅ 存在 [#2712] | ✅ 已修复 |
| **安装后界面无法正常打开** | ✅ 部分用户出现 | ✅ 已修复（VC++ Runtime 检测 + .NET 10 全新构建） |
| **中文支持** | ❌ 仅部分翻译 | ✅ 完整简体中文界面 + 硬编码汉化 |
| **ARM64 原生支持** | ❌ 不支持 | ✅ 支持 |
| **企业级凭据集成** | ❌ 不支持 | ✅ 1Password / OpenBao / Delinea / Passwordstate |
| **连接面板颜色区分** | ❌ 不支持 | ✅ 支持（生产/测试/开发环境颜色标签） |
| **面板自动隐藏绑定** | ❌ 不支持 | ✅ 连接与配置面板联动展开 |
| **权限控制 (RBAC/ACL)** | ❌ 不支持 | ✅ 支持角色权限管理 |
| **Apple Remote Desktop** | ❌ 不支持 | ✅ 支持 ARD 协议 |
| **PostgreSQL 数据库** | ❌ 不支持 | ✅ 支持 |
| **AWS EC2 地址解析** | ❌ 不支持 | ✅ 支持 |

---

## 🚀 新增功能

### 🔒 企业凭据集成
- **1Password** — 通过 CLI 集成凭据获取
- **OpenBao / HashiCorp Vault** — 支持 KV、LDAP Dynamic、LDAP Static、SSH OTP 引擎
- **Delinea (Thycotic) Secret Server** — API 集成
- **Clickstudios Passwordstate** — API 连接器

### 🎨 连接面板颜色标签
为不同环境的连接面板设置颜色边框，直观区分：
- 🔴 生产环境 = 红色
- 🟡 预发布环境 = 黄色
- 🟢 测试环境 = 绿色
- 🔵 开发环境 = 蓝色
- 🟣 自定义颜色

### 📐 面板绑定（Panel Binding）
当「连接树」和「配置面板」设置为自动隐藏模式时，点击任一面板会联动展开，提升操作效率。

### 🔐 权限控制（RBAC/ACL）
内置基于角色的访问控制，支持：
- `Hidden` — 隐藏
- `ReadOnly` — 只读
- `WriteAllow` — 允许写入
- 管理员角色密码保护

### 🖥 新协议支持
- **Apple Remote Desktop (ARD)** — 管理 macOS 设备
- **PowerShell Remoting** — 原生支持

---

## 🛠 Bug 修复（本分支特有）

相比原版 mRemoteNG，本分支解决了以下导致崩溃和界面无法打开的关键问题：

1. **启动流程优化** — 修复密码对话框被启动画面遮挡，确保首次启动正常显示
2. **VC++ Runtime 缺失检测** — 启动时自动检测并引导安装 Visual C++ Redistributable，避免因缺少运行时而崩溃
3. **选项窗口修复** — 修正控件布局错位，防止界面乱码
4. **SSH 快速连接异常** — 修复空引用崩溃
5. **HTTP/HTTPS 协议** — 补齐缺失的用户名字段，支持多并发连接
6. **VNC 断开引用** — 修复对象引用异常
7. **注册表路径修正** — 修正 64 位系统下的正确注册表路径
8. **PuTTY 密码安全** — 使用密码文件而非明文密码

### 安全修复
- SQL 注入漏洞 — 参数化查询修复
- 命令注入漏洞 — Process.Start 安全检查
- XXE 漏洞 — XML 反序列化防护
- 路径遍历漏洞 — 文件操作安全检查

---

## ✨ 其他改进

- **.NET 10.0** — 全面升级至最新 .NET 框架
- **ARM64 原生构建** — 完整支持 Windows ARM64 设备
- **自包含发布** — 支持 x64 和 ARM64 独立发布包（无需预装运行时）
- **PostgreSQL 数据库支持** — 除 SQL Server / MySQL 外的第三种数据库后端
- **AWS EC2 集成** — 从 AWS 自动获取实例 IP 地址
- **开源自包含的 PuTTYNG** — x64 原生版本，已签名
- **改进的设置对话框** — 可作为可停靠面板打开
- **启动时记住上次打开的连接文件**
- **连接自动重连增强** — 真正的自动重连能力

---

## 📥 下载

### 直接下载
从 GitHub Releases 页面获取最新安装包：

👉 https://github.com/LuoCoreOpenCode/mRemoteNG-Chinese/releases

提供两种格式：
- **MSI 安装包**（推荐）
- **便携版 ZIP**（解压即用）

### 系统要求
- Windows 10 / 11 / Server 2016+（x64 或 ARM64）
- [Microsoft .NET Desktop Runtime 10.0](https://dotnet.microsoft.com/download/dotnet/10.0)（便携版无需）
- [Microsoft Visual C++ Redistributable 2015–2026](https://aka.ms/vs/18/release/vc_redist.x64.exe)（启动时会自动检测）

---

## 🔧 支持的协议

| 协议 | 说明 |
|------|------|
| RDP | 远程桌面协议 |
| VNC | 虚拟网络计算 |
| SSH | 安全 Shell |
| Telnet | 远程登录 |
| HTTP / HTTPS | 网页浏览 |
| Rlogin | 远程登录 |
| Raw Socket | 原始套接字 |
| PowerShell | PowerShell 远程管理 |
| AnyDesk | AnyDesk 远程控制 |
| ARD | Apple Remote Desktop |

---

## 🌐 本地化

本分支提供 **完整简体中文** 界面翻译：
- 完整的 `.resx` 语言资源文件
- SQL Server 配置页面等核心界面硬编码汉化
- 中文错误提示信息
- 中文操作文档

支持语言：简体中文 (zh-CN) / 繁体中文 (zh-TW) / 英语 (en) 等

---

## 📄 开源协议

基于 [GPL-2.0](COPYING.txt) 协议开源。

mRemoteNG-Chinese 是 mRemoteNG 的衍生分支，所有修改均遵守原项目开源协议。

---

<p align="center">
  <i>如果你觉得这个项目有帮助，请给一个 ⭐</i>
</p>
