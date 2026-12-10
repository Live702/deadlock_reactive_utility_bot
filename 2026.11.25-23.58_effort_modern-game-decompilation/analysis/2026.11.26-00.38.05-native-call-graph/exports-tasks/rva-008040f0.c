
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1808040f0(void)

{
  longlong unaff_GS_OFFSET;
  
  if (*(int *)(*(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x58) + (ulonglong)__tls_index * 8) +
              0x4b48) < _DAT_183c68934) {
    FUN_1828cd2bc(&DAT_183c68934);
    if (_DAT_183c68934 == -1) {
      FUN_1828cd6b8(FUN_182936690);
      FUN_1828cd250(&DAT_183c68934);
      return 0x183703558;
    }
  }
  return 0x183703558;
}

