using MessagePack;
using ProtoBuf;

namespace ObjectSerializer
{
    [ProtoContract]
    [MessagePackObject]
    public class Inventario
    {
        [ProtoMember(1)]
        [Key(0)]
        public List<Item> Itens { get; set; }
        [ProtoMember(2)]
        [Key(1)]
        public string Buff { get; set; }
    }
}
