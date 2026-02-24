#define CORE_ASSEMBLY "System.Runtime"
#define TARGET_FRAMEWORK_NAME ".NETCoreApp,Version=v3.0"
#define TARGET_FRAMEWORK_DISPLAY_NAME ".NET Core 3.0"
#define CORE_ASSEMBLY_PUBLIC_KEY_TOKEN "(B0 3F 5F 7F 11 D5 0A 3A)"

.assembly extern CORE_ASSEMBLY
{
  .publickeytoken = CORE_ASSEMBLY_PUBLIC_KEY_TOKEN
  .ver 4:2:1:0
}
.assembly extern System.Runtime.Extensions
{
  .publickeytoken = (B0 3F 5F 7F 11 D5 0A 3A)
  .ver 4:2:1:0
}