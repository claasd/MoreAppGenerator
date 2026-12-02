#pragma warning disable CS0612
#pragma warning disable CS0618

using System;
using Caffoa;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.Implementation.Model.Resources {
/// AUTOGENERED BY caffoa ///
    public sealed  partial class ResourceUri : IEquatable<ResourceUri> {
        public const string ResourceUriObjectName = "ResourceUri";
        [JsonProperty("secureUri")]
        public string SecureUri { get; set; }

        [JsonProperty("contentType")]
        public string ContentType { get; set; }

        public ResourceUri(){}
        public ResourceUri(ResourceUri other) {
            SecureUri = other.SecureUri;
            ContentType = other.ContentType;
        }
        public ResourceUri ToResourceUri() => new ResourceUri(this);
        public bool Equals(ResourceUri other) {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            var result = SecureUri == other.SecureUri
                && ContentType == other.ContentType;
            if(result) _PartialEquals(other, ref result);
            return result;
        }
        partial void _PartialEquals(ResourceUri other, ref bool result);
        public override bool Equals(object obj) => Equals(obj as ResourceUri);
        public override int GetHashCode() {
            var hashCode = new HashCode();
            hashCode.Add(SecureUri);
            hashCode.Add(ContentType);
            _PartialHashCode(ref hashCode);
            return hashCode.ToHashCode();
        }
        partial void _PartialHashCode(ref HashCode hashCode);
    }
}
