using ObjectSerializer.BinarySerializers;
using Serializer = ObjectSerializer.BinarySerializers;
namespace ObjectSerializer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Serialização
            var persons = new List<Personagem>
            {
                new Personagem
                {
                    Id = 1,
                    Name = "Alice",
                    Dinheiro = 1254.67m,
                    PosicaoNS = -333,
                    PosicaoLO = 100,
                    Inventario = new Inventario
                    {
                        Itens = new List<Item>
                        {
                            new Item { id = 1, Nome = 1001 },
                            new Item { id = 2, Nome = 1002 }
                        },
                        Buff = "Velocidade"
                    }
                },
                new Personagem
                {
                    Id = 2,
                    Name = "Bruno",
                    Dinheiro = 500.00m,
                    PosicaoNS = 200,
                    PosicaoLO = 50,
                    Inventario = new Inventario
                    {
                        Itens = new List<Item>
                        {
                            new Item { id = 3, Nome = 2001 }
                        },
                        Buff = "Força"
                    }
                },
                new Personagem
                {
                    Id = 3,
                    Name = "Carla",
                    Dinheiro = 3000.99m,
                    PosicaoNS = 0,
                    PosicaoLO = 0,
                    Inventario = new Inventario
                    {
                        Itens = new List<Item>
                        {
                            new Item { id = 4, Nome = 3001 },
                            new Item { id = 5, Nome = 3002 },
                            new Item { id = 6, Nome = 3003 }
                        },
                        Buff = "Defesa"
                    }
                },
                new Personagem
                {
                    Id = 4,
                    Name = "Diego",
                    Dinheiro = 750.25m,
                    PosicaoNS = 100,
                    PosicaoLO = -50,
                    Inventario = new Inventario
                    {
                        Itens = new List<Item>(),
                        Buff = null
                    }
                }
            };

            ISerializer IMessagePack = new Serializer.MessagePack();
            ISerializer IProtoBuf = new Serializer.Protobuf();

            // Serializar usando MessagePack
            byte[] serializedData = IMessagePack.Serialize(persons);
            // Deserializar usando MessagePack
            var deserializedPersonsMessage = IMessagePack.Deserialize<List<Personagem>>(serializedData);

            // Serializar usando ProtoBuf
            IProtoBuf.SerializeToFile(persons,"Proto.bin");
            // Deserializar usando ProtoBuf
            var deserializedPersonsProto = IProtoBuf.DeserializeFromFile<List<Personagem>>("Proto.bin");

        }
    }
}
