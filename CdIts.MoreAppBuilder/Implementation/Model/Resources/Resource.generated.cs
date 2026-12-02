#pragma warning disable CS0612
#pragma warning disable CS0618

using System;
using Caffoa;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.Implementation.Model.Resources {
/// AUTOGENERED BY caffoa ///
    public sealed  partial class Resource : IEquatable<Resource> {
        public const string ResourceObjectName = "Resource";
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("customerId")]
        public long? CustomerId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("contentType")]
        public string ContentType { get; set; }

        [JsonProperty("shared")]
        public bool? Shared { get; set; }

        public Resource(){}
        public Resource(Resource other) {
            Id = other.Id;
            CustomerId = other.CustomerId;
            Name = other.Name;
            ContentType = other.ContentType;
            Shared = other.Shared;
        }
        public Resource ToResource() => new Resource(this);
        public bool Equals(Resource other) {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            var result = Id == other.Id
                && CustomerId == other.CustomerId
                && Name == other.Name
                && ContentType == other.ContentType
                && Shared == other.Shared;
            if(result) _PartialEquals(other, ref result);
            return result;
        }
        partial void _PartialEquals(Resource other, ref bool result);
        public override bool Equals(object obj) => Equals(obj as Resource);
        public override int GetHashCode() {
            var hashCode = new HashCode();
            hashCode.Add(Id);
            hashCode.Add(CustomerId);
            hashCode.Add(Name);
            hashCode.Add(ContentType);
            hashCode.Add(Shared);
            _PartialHashCode(ref hashCode);
            return hashCode.ToHashCode();
        }
        partial void _PartialHashCode(ref HashCode hashCode);
    }
}
