// Eithery: Eloquent Extensions
// Enum ActivationMode
// A dummy enumeration for test purposes
//
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace EloquentExtensions.Specs
{
    [DataContract]
    [TestDisplayName("Available activation modes")]
    internal enum ActivationMode
    {
        [TestDisplayName("Undefined")]
        Undefined,

        [EnumMember]
        [TestDisplayName("Singleton mode")]
        Singleton,

        [TestDisplayName("Single call mode")]
        SingleCall,

        [TestDisplayName("Client activation")]
        [XmlElement]
        [XmlElement("SomeName")]
        [XmlElement(typeof(ActivationMode))]
        Client,

        Other,

        [TestDisplayName("   ")]
        Failed
    }
}
