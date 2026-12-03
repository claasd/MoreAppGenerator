#pragma warning disable CS0612
#pragma warning disable CS0618

using System;
using Caffoa;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.Implementation.Model.Resources {
/// AUTOGENERED BY caffoa ///
    public sealed  partial class ResourceUpload : IEquatable<ResourceUpload> {
        public const string ResourceUploadObjectName = "ResourceUpload";
        [JsonProperty("file", Required = Required.Always)]
        public string File { get; set; }

        /// <summary>
        /// Display name of the resource (platform uses the file name without extension)
        /// </summary>
        [JsonProperty("name", Required = Required.Always)]
        public string Name { get; set; }

        [JsonProperty("shared")]
        public bool? Shared { get; set; } = false;

        /// <summary>
        /// Import format. The platform always sends `PNG`, also for JPEG files; other values like `JPG` are rejected with 400 "Request data not mappable".
        /// </summary>
        [JsonProperty("importFormat")]
        public string ImportFormat { get; set; }

        public ResourceUpload(){}
        public ResourceUpload(ResourceUpload other) {
            File = other.File;
            Name = other.Name;
            Shared = other.Shared;
            ImportFormat = other.ImportFormat;
        }
        public ResourceUpload ToResourceUpload() => new ResourceUpload(this);
        public bool Equals(ResourceUpload other) {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            var result = File == other.File
                && Name == other.Name
                && Shared == other.Shared
                && ImportFormat == other.ImportFormat;
            if(result) _PartialEquals(other, ref result);
            return result;
        }
        partial void _PartialEquals(ResourceUpload other, ref bool result);
        public override bool Equals(object obj) => Equals(obj as ResourceUpload);
        public override int GetHashCode() {
            var hashCode = new HashCode();
            hashCode.Add(File);
            hashCode.Add(Name);
            hashCode.Add(Shared);
            hashCode.Add(ImportFormat);
            _PartialHashCode(ref hashCode);
            return hashCode.ToHashCode();
        }
        partial void _PartialHashCode(ref HashCode hashCode);
    }
}
