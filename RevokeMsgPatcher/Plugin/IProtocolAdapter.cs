using System; using System.Collections.Generic; using RevokeMsgPatcher.Model;

namespace RevokeMsgPatcher.Plugin
{
    /// <summary>
    /// 协议适配器接口
    /// </summary>
    public interface IProtocolAdapter
    {
        /// <summary>
        /// 解析撤回消息协议
        /// </summary>
        /// <param name="data">协议数据</param>
        /// <returns>撤回消息信息</returns>
        RevokeMessageInfo ParseRevokeProtocol(byte[] data);

        /// <summary>
        /// 构建撤回消息响应
        /// </summary>
        /// <param name="revokeInfo">撤回消息信息</param>
        /// <returns>响应数据</returns>
        byte[] BuildRevokeResponse(RevokeMessageInfo revokeInfo);

        /// <summary>
        /// 加密撤回消息数据
        /// </summary>
        /// <param name="data">原始数据</param>
        /// <returns>加密后的数据</returns>
        byte[] EncryptRevokeData(byte[] data);

        /// <summary>
        /// 解密撤回消息数据
        /// </summary>
        /// <param name="data">加密后的数据</param>
        /// <returns>解密后的原始数据</returns>
        byte[] DecryptRevokeData(byte[] data);
    }

    /// <summary>
    /// 撤回消息信息
    /// </summary>
    public class RevokeMessageInfo
    {
        /// <summary>
        /// 消息ID
        /// </summary>
        public string MessageId { get; set; }

        /// <summary>
        /// 发送者ID
        /// </summary>
        public string SenderId { get; set; }

        /// <summary>
        /// 接收者ID
        /// </summary>
        public string ReceiverId { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 撤回时间
        /// </summary>
        public DateTime RevokeTime { get; set; }

        /// <summary>
        /// 原始消息时间
        /// </summary>
        public DateTime OriginalTime { get; set; }
    }
}