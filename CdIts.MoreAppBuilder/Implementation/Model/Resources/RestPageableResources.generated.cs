#pragma warning disable CS0612
#pragma warning disable CS0618

using System;
using Caffoa;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;

namespace MoreAppBuilder.Implementation.Model.Resources {
/// AUTOGENERED BY caffoa ///
    public sealed  partial class RestPageableResources : IEquatable<RestPageableResources> {
        public const string RestPageableResourcesObjectName = "RestPageableResources";
        [JsonProperty("content")]
        public ICollection<ResourceListItem> Content { get; set; } = new List<ResourceListItem>();

        [JsonProperty("empty")]
        public bool? Empty { get; set; }

        [JsonProperty("first")]
        public bool? First { get; set; }

        [JsonProperty("last")]
        public bool? Last { get; set; }

        [JsonProperty("number")]
        public int? Number { get; set; }

        [JsonProperty("numberOfElements")]
        public int? NumberOfElements { get; set; }

        [JsonProperty("size")]
        public int? Size { get; set; }

        [JsonProperty("totalElements")]
        public long? TotalElements { get; set; }

        [JsonProperty("totalPages")]
        public int? TotalPages { get; set; }

        public RestPageableResources(){}
        public RestPageableResources(RestPageableResources other) {
            Content = other.Content?.Select(value=>value?.ToResourceListItem())?.ToList();
            Empty = other.Empty;
            First = other.First;
            Last = other.Last;
            Number = other.Number;
            NumberOfElements = other.NumberOfElements;
            Size = other.Size;
            TotalElements = other.TotalElements;
            TotalPages = other.TotalPages;
        }
        public RestPageableResources ToRestPageableResources() => new RestPageableResources(this);
        public bool Equals(RestPageableResources other) {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            var result = (other.Content is null ? Content is null : Content?.SequenceEqual(other.Content) ?? other.Content is null)
                && Empty == other.Empty
                && First == other.First
                && Last == other.Last
                && Number == other.Number
                && NumberOfElements == other.NumberOfElements
                && Size == other.Size
                && TotalElements == other.TotalElements
                && TotalPages == other.TotalPages;
            if(result) _PartialEquals(other, ref result);
            return result;
        }
        partial void _PartialEquals(RestPageableResources other, ref bool result);
        public override bool Equals(object obj) => Equals(obj as RestPageableResources);
        public override int GetHashCode() {
            var hashCode = new HashCode();
            hashCode.Add(Content);
            hashCode.Add(Empty);
            hashCode.Add(First);
            hashCode.Add(Last);
            hashCode.Add(Number);
            hashCode.Add(NumberOfElements);
            hashCode.Add(Size);
            hashCode.Add(TotalElements);
            hashCode.Add(TotalPages);
            _PartialHashCode(ref hashCode);
            return hashCode.ToHashCode();
        }
        partial void _PartialHashCode(ref HashCode hashCode);
    }
}
