# 小米路由器登录算法实现

## 项目简介

本项目实现了小米路由器的登录加密算法，用于生成登录所需的加密参数，支持通过HTTP请求登录小米路由器管理界面。

## 功能展示

![功能展示](img/Snipaste_2026-02-27_00-33-38.png)

## 支持设备

- 小米路由器AX3000
- 小米路由器AX1800

> 其他型号未测试，可能需要根据实际情况调整。

## 功能说明

- 生成登录所需的Nonce值
- 基于SHA1算法加密密码
- 构建登录请求参数
- 发送登录请求并获取响应

## 如何使用

### 1. 克隆项目

```bash
git clone <repository-url>
cd MiWIFI
```

### 2. 安装依赖

本项目使用了`WodToolKit.Http`库，需要确保该依赖已安装。

### 3. 修改密码

在`Program.cs`文件中修改登录密码：

```csharp
string encryptedPassword = encrypt.OldPwd("your_password_here");
```

### 4. 运行项目

```bash
dotnet run
```

## 代码结构

### 主要类和方法

#### `MiWIFI.Encrypt` 类

- **`Init()`**：生成Nonce值，用于后续的密码加密
  - 返回值：生成的Nonce字符串

- **`OldPwd(string password)`**：根据明文密码生成加密后的密码
  - 参数：用户输入的明文密码
  - 返回值：SHA1哈希的十六进制字符串（小写）

- **`ComputeSha1Hex(string input)`**：计算输入字符串的SHA1哈希值
  - 参数：输入字符串
  - 返回值：40位小写十六进制哈希字符串

### 登录流程

1. 初始化`Encrypt`实例
2. 调用`Init()`生成Nonce值
3. 调用`OldPwd()`生成加密后的密码
4. 构建登录请求参数
5. 发送HTTP POST请求到路由器
6. 获取并输出响应结果

## 加密原理

密码加密过程遵循以下步骤：

1. 生成Nonce值，格式为：`{type}_{deviceId}_{time}_{random}`
   - type：固定为0
   - deviceId：固定为"b0:25:aa:94:8a:e1"
   - time：当前Unix时间戳（秒）
   - random：0-9999之间的随机数

2. 计算密码哈希：
   - 第一步：计算 `SHA1(password + key)`，其中key为固定值"a2ffa5c9be07488bbb04a3a47d3c5f6a"
   - 第二步：计算 `SHA1(nonce + 第一步结果)`
   - 最终结果即为登录所需的密码参数

## 注意事项

1. 本项目使用的deviceId为固定值，可能需要根据实际设备调整
2. 密码加密算法可能会随着路由器固件更新而变化
3. 请确保路由器IP地址正确（默认为192.168.31.1）
4. 仅用于学习和个人使用，请勿用于非法用途

## 示例输出

运行项目后，控制台将输出登录参数和响应结果，例如：

```
{ username = admin, password = 5f4dcc3b5aa765d61d8327deb882cf99, logtype = 2, nonce = 0_b0:25:aa:94:8a:e1_1677721600_1234 }
{"url":"/cgi-bin/luci/;stok=fd4412f3bbe7f96ac4235a2489a2dace/web/home","token":"fd4412f3bbe7f96ac4235a2489a2dace","code":0}
```

## 技术栈

- C#
- .NET 10.0
- WodToolKit.Http
- System.Security.Cryptography

## 许可证

本项目采用MIT许可证，详见LICENSE文件。