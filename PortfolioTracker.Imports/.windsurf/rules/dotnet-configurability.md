---
trigger: always_on
---

Windsurf Rules
Required Configuration Structure
All applications must have an appsettings.json file
Environment-specific settings must be in appsettings.{Environment}.json
Sensitive data must not be in committed configuration files
Configuration Classes
Must be POCOs with public properties
Must have default values for all properties
Must include a constant SectionName field
Must use data annotations for validation where appropriate
Configuration Registration
Must use the Options pattern
Must validate configuration at startup
Should use extension methods for registration
Secrets Management
Must use User Secrets for development
Must use environment variables or secure secret stores for production
Must not hardcode secrets in any file
Environment Variables
Must follow the standard naming convention (UPPER_SNAKE_CASE)
Must use double underscores (__) for hierarchical sections
By implementing these guidelines as a Windsurf rule, you'll ensure that all .NET applications in your portfolio have a robust, secure, and flexible configuration system that supports both predefined values and environment variables.
