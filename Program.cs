using System.Security.Cryptography;
using System.Text;
using WodToolKit.Http;

/**
 * 适配 小米路由器AX3000、小米路由器AX1800 其他均未测试。
 */

MiWIFI.Encrypt encrypt = new MiWIFI.Encrypt();
string nonce = encrypt.Init();
string encryptedPassword = encrypt.OldPwd("your_password_here");
var loginParams = new
{
    username = "admin",
    password = encryptedPassword,
    logtype = 2,
    nonce = nonce
};
Console.WriteLine(loginParams);
HttpRequestClass http = new HttpRequestClass();
http.Open("http://192.168.31.1/cgi-bin/luci/api/xqsystem/login", HttpMethod.Post);
http.Send(new Dictionary<string, string>()
{
    {"username","admin" },
    {"password", encryptedPassword},
    {"logtype", "2"},
    {"nonce", nonce},
});
Console.WriteLine(http.GetResponse().Body);