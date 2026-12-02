#pragma warning disable CS0612
#pragma warning disable CS0618

using System;
using Caffoa;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.Implementation.Model.Resources {
/// AUTOGENERED BY caffoa ///
    public sealed  partial class ResourceListItem : IEquatable<ResourceListItem> {
        public const string ResourceListItemObjectName = "ResourceListItem";
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("length")]
        public long? Length { get; set; }

        [JsonProperty("meta")]
        public ResourceMeta Meta { get; set; }

        /// <summary>
        /// Signed query string (`f=...&h=...&e=...`) for the download endpoint
        /// </summary>
        [JsonProperty("secureUri")]
        public string SecureUri { get; set; }

        public ResourceListItem(){}
        public ResourceListItem(ResourceListItem other) {
            Id = other.Id;
            Length = other.Length;
            Meta = other.Meta?.ToResourceMeta();
            SecureUri = other.SecureUri;
        }
        public ResourceListItem ToResourceListItem() => new ResourceListItem(this);
        public bool Equals(ResourceListItem other) {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            var result = Id == other.Id
                && Length == other.Length
                && (Meta?.Equals(other.Meta) ?? other.Meta is null)
                && SecureUri == other.SecureUri;
            if(result) _PartialEquals(other, ref result);
            return result;
        }
        partial void _PartialEquals(ResourceListItem other, ref bool result);
        public override bool Equals(object obj) => Equals(obj as ResourceListItem);
        public override int GetHashCode() {
            var hashCode = new HashCode();
            hashCode.Add(Id);
            hashCode.Add(Length);
            hashCode.Add(Meta);
            hashCode.Add(SecureUri);
            _PartialHashCode(ref hashCode);
            return hashCode.ToHashCode();
        }
        partial void _PartialHashCode(ref HashCode hashCode);
    }
}
