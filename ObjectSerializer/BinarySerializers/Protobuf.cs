using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MessagePack;
using ProtoBuf;

namespace ObjectSerializer.BinarySerializers
{
    internal class Protobuf : ISerializer
    {
        public byte[] Serialize<T>(T _data)
        {
            throw new NotImplementedException();
        }
        public void SerializeToFile<T>(T _data, string _path)
        {
            using (var file = File.Create(_path))
            {
                Serializer.Serialize(file, _data);
            }
        }
        public T Deserialize<T>(byte[] _data)
        {
            throw new NotImplementedException();
        }
        public T DeserializeFromFile<T>(string _path)
        {
            using (var file = File.OpenRead(_path))
            {
                return Serializer.Deserialize<T>(file);
            }
        }
    }
}
