using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MessagePack;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ObjectSerializer.BinarySerializers
{
    internal class MessagePack : ISerializer
    {
        public byte[] Serialize<T>(T _data)
        {
            return MessagePackSerializer.Serialize(_data);
        }
        public void SerializeToFile<T>(T _data, string _path)
        {
            byte[] bytes = MessagePackSerializer.Serialize(_data);
            
            using (FileStream fs = new FileStream(_path, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Flush();

                byte[] myBytes = bytes;
                writer.Write(myBytes, 0, myBytes.Length);
            }
            
        }
        public T Deserialize<T>(byte[] _data)
        {
            return MessagePackSerializer.Deserialize<T>(_data);
        }
        public T DeserializeFromFile<T>(string _path)
        {
            byte[] _data;
            using (BinaryReader reader = new BinaryReader(File.Open(_path, FileMode.Open)))
            {
                _data = reader.ReadBytes((int)reader.BaseStream.Length);
            }
            return MessagePackSerializer.Deserialize<T>(_data);
        }
    }
}
