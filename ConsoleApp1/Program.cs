// See https://aka.ms/new-console-template for more information
using SKIT.FlurlHttpClient.Wechat.Work;
using SKIT.FlurlHttpClient.Wechat.Work.Models;

Console.WriteLine("Hello, World!");
var option = new WechatWorkClientOptions()
{
    CorpId = "ww09cf4fce53617909",
    AgentSecret = "s7GMGbjoonnH2OB3RK68vIr1fOfTEVXN5FP27JNdl_Q",
    AgentId= 1000022

};
var client = new WechatWorkClient(option);

var TokenRequest = new CgibinGetTokenRequest();
var Resp = await client.ExecuteCgibinGetTokenAsync(TokenRequest);

var request = new CgibinMessageSendRequest()
{
     MessageContentForText = new CgibinMessageSendRequest.Types.TextMessage()
     {
          Content = " 各个消息类型的具体POST格式请阅后续“消息类型”部分。\r\n- 如果有在管理端对应用设置“在微工作台中始终进入主页”，应用在微信端只能接收到文本消息，并且文本消息的长度限制为20字节，超过20字节会被截断。同时其他消息类型也会转换为文本消息，"
     },
     ToUserIdList = new List<string>()
     {
         "201GUOFENG"
     },
     MessageType = "text",
     IsSafe = true,
     AccessToken = Resp.AccessToken

};

var res = await client.ExecuteCgibinMessageSendAsync(request);

Console.ReadLine();

