#pragma warning disable CS0612
#pragma warning disable CS0618

using System;
using Caffoa;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.Implementation.Model.Resources {
/// AUTOGENERED BY caffoa ///
    public sealed  partial class ResourceMeta : IEquatable<ResourceMeta> {
        public const string ResourceMetaObjectName = "ResourceMeta";
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("contentType")]
        public string ContentType { get; set; }

        public ResourceMeta(){}
        public ResourceMeta(ResourceMeta other) {
            Name = other.Name;
            ContentType = other.ContentType;
        }
        public ResourceMeta ToResourceMeta() => new ResourceMeta(this);
        public bool Equals(ResourceMeta other) {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            var result = Name == other.Name
                && ContentType == other.ContentType;
            if(result) _PartialEquals(other, ref result);
            return result;
        }
        partial void _PartialEquals(ResourceMeta other, ref bool result);
        public override bool Equals(object obj) => Equals(obj as ResourceMeta);
        public override int GetHashCode() {
            var hashCode = new HashCode();
            hashCode.Add(Name);
            hashCode.Add(ContentType);
            _PartialHashCode(ref hashCode);
            return hashCode.ToHashCode();
        }
        partial void _PartialHashCode(ref HashCode hashCode);
    }
}
