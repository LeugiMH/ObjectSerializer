using MessagePack;
using ProtoBuf;

namespace ObjectSerializer
{
    [ProtoContract]
    [MessagePackObject]
    public class Item
    {
        [ProtoMember(1)]
        [Key(0)]
        public int id { get; set; }
        [ProtoMember(2)]
        [Key(1)]
        public int Nome { get; set; }
    }
}
