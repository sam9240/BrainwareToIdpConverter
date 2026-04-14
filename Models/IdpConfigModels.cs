using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BrainwareToIdpConverter.Models
{
    // Step 1: Root config class
    public class IdpConfig
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("enableFieldSuggestions")]
        public bool EnableFieldSuggestions { get; set; } = true;

        [JsonPropertyName("configuration")]
        public Configuration Configuration { get; set; }

        [JsonPropertyName("enableClassSuggestions")]
        public bool EnableClassSuggestions { get; set; } = true;

        [JsonPropertyName("documents")]
        public List<object> Documents { get; set; } = new List<object>();

        [JsonPropertyName("contentFileReferences")]
        public List<object> ContentFileReferences { get; set; } = new List<object>();
    }

    // Step 2: Configuration class
    public class Configuration
    {
        [JsonPropertyName("profiles")]
        public ProfilesConfig Profiles { get; set; }

        [JsonPropertyName("classification")]
        public ClassificationConfig Classification { get; set; }

        [JsonPropertyName("extraction")]
        public ExtractionConfig Extraction { get; set; }

        [JsonPropertyName("separation")]
        public SeparationConfig Separation { get; set; }

        [JsonPropertyName("sources")]
        public List<object> Sources { get; set; } = new List<object>();

        [JsonPropertyName("packaging")]
        public PackagingConfig Packaging { get; set; }
    }

    // Step 3: Profiles classes
    public class ProfilesConfig
    {
        [JsonPropertyName("recognition")]
        public ProfileReference Recognition { get; set; }

        [JsonPropertyName("classification")]
        public ProfileReference Classification { get; set; }

        [JsonPropertyName("extraction")]
        public ProfileReference Extraction { get; set; }

        [JsonPropertyName("separation")]
        public ProfileReference Separation { get; set; }
    }

    public class ProfileReference
    {
        [JsonPropertyName("profileId")]
        public string ProfileId { get; set; }

        [JsonPropertyName("versionId")]
        public string VersionId { get; set; } = "1.0";
    }

    // Step 4: Classification class
    public class ClassificationConfig
    {
        [JsonPropertyName("documentClassDefinitions")]
        public List<DocumentClassDefinition> DocumentClassDefinitions { get; set; } = new List<DocumentClassDefinition>();

        [JsonPropertyName("defaultClassId")]
        public string DefaultClassId { get; set; } = "";

        [JsonPropertyName("reviewThreshold")]
        public double ReviewThreshold { get; set; } = 0.8;

        [JsonPropertyName("classAssignmentThreshold")]
        public double ClassAssignmentThreshold { get; set; } = 0.8;

        [JsonPropertyName("classCandidatesMinDistance")]
        public double ClassCandidatesMinDistance { get; set; } = 0.05;

        [JsonPropertyName("pageLimit")]
        public int PageLimit { get; set; } = 10;
    }

    // Step 5: Document class definition
    public class DocumentClassDefinition
    {
        [JsonPropertyName("parentClassId")]
        public string ParentClassId { get; set; }

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("includesOMR")]
        public bool IncludesOMR { get; set; } = false;

        [JsonPropertyName("ignoreForAuto")]
        public bool IgnoreForAuto { get; set; } = false;

        [JsonPropertyName("ignoreForReview")]
        public bool IgnoreForReview { get; set; } = false;

        [JsonPropertyName("overrideThresholds")]
        public bool OverrideThresholds { get; set; } = false;

        [JsonPropertyName("colorCode")]
        public string ColorCode { get; set; }
    }

    // Step 6: Extraction config classes
    public class ExtractionConfig
    {
        [JsonPropertyName("fieldDefinitionsByClass")]
        public List<FieldDefinitionsByClass> FieldDefinitionsByClass { get; set; } = new List<FieldDefinitionsByClass>();
    }

    public class FieldDefinitionsByClass
    {
        [JsonPropertyName("documentClassId")]
        public string DocumentClassId { get; set; }

        [JsonPropertyName("validationProcessId")]
        public string ValidationProcessId { get; set; }

        [JsonPropertyName("validationProcessName")]
        public string ValidationProcessName { get; set; }

        [JsonPropertyName("validationProcessModelId")]
        public string ValidationProcessModelId { get; set; }

        [JsonPropertyName("fieldDefinitions")]
        public List<FieldDefinition> FieldDefinitions { get; set; } = new List<FieldDefinition>();

        [JsonPropertyName("fieldReviewThreshold")]
        public double FieldReviewThreshold { get; set; } = 0.8;

        [JsonPropertyName("ocrConfidenceThreshold")]
        public double OcrConfidenceThreshold { get; set; } = 0.7;

        [JsonPropertyName("formModelKey")]
        public string FormModelKey { get; set; }
    }

    // Step 7: Field definition classes
    public class FieldDefinition
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("dataType")]
        public string DataType { get; set; } = "Text";

        [JsonPropertyName("format")]
        public string Format { get; set; } = "";

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("dataSourceType")]
        public string DataSourceType { get; set; } = "TextLayout";

        [JsonPropertyName("ignoreForAuto")]
        public bool IgnoreForAuto { get; set; } = false;

        [JsonPropertyName("ignoreForReview")]
        public bool IgnoreForReview { get; set; } = false;

        [JsonPropertyName("redactionMode")]
        public string RedactionMode { get; set; } = "None";

        [JsonPropertyName("validation")]
        public ValidationConfig Validation { get; set; } = new ValidationConfig();

        [JsonPropertyName("formats")]
        public List<object> Formats { get; set; } = new List<object>();
    }

    public class ValidationConfig
    {
        [JsonPropertyName("required")]
        public bool Required { get; set; } = false;
    }

    // Step 8: Separation and Packaging classes
    public class SeparationConfig
    {
        [JsonPropertyName("documentClassDefinitions")]
        public List<DocumentClassDefinition> DocumentClassDefinitions { get; set; } = new List<DocumentClassDefinition>();
    }

    public class PackagingConfig
    {
        [JsonPropertyName("documentClassDefinitions")]
        public List<PackagingClassDefinition> DocumentClassDefinitions { get; set; } = new List<PackagingClassDefinition>();
    }

    public class PackagingClassDefinition
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("outputDocument")]
        public OutputDocument OutputDocument { get; set; } = new OutputDocument();
    }

    public class OutputDocument
    {
        [JsonPropertyName("fileFormat")]
        public string FileFormat { get; set; } = "pdf";
    }
}
