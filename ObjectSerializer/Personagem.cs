using MessagePack;
using ProtoBuf;

namespace ObjectSerializer
{
    [ProtoContract]
    [MessagePackObject]
    public class Personagem
    {
        // Use [Key] para identificar os campos (pode ser índice ou nome)
        [ProtoMember(1)]
        [Key(0)]
        public int Id { get; set; }
        [ProtoMember(2)]
        [Key(1)]
        public string Name { get; set; }
        [ProtoMember(3)]
        [Key(2)]
        public decimal Dinheiro { get; set; }
        [ProtoMember(4)]
        [Key(3)]
        public int PosicaoNS { get; set; }
        [ProtoMember(5)]
        [Key(4)]
        public int PosicaoLO { get; set; }
        [ProtoMember(6)]
        [Key(5)]
        public Inventario Inventario { get; set; }
    }
}
