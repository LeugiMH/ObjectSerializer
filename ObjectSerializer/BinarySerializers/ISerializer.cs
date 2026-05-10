using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectSerializer.BinarySerializers
{
    internal interface ISerializer
    {
        byte[] Serialize<T>(T _data);
        void SerializeToFile<T>(T _data, string _path);
        T Deserialize<T>(byte[] _data);
        T DeserializeFromFile<T>(string _path);
    }
}
