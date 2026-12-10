
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18060bfe0(longlong *param_1)

{
  char cVar1;
  undefined4 auStackX_8 [8];
  undefined *puStack_48;
  longlong *plStack_40;
  undefined **ppuStack_10;
  
  cVar1 = (**(code **)(*param_1 + 0xac8))();
  if ((cVar1 != '\0') && ((char)param_1[0x1aa] != '\0')) {
    cVar1 = (**(code **)(*param_1 + 0xe00))(param_1);
    if ((cVar1 == '\0') || ((DAT_1836eec21 == '\0' || (*(char *)(_DAT_183c0d0a8 + 0x58) == '\0'))))
    {
      FUN_181d72c80(param_1);
      *(undefined1 *)(param_1 + 0x1aa) = 0;
      FUN_180a0e320(auStackX_8,*(undefined4 *)(param_1[2] + 0x38));
      *(undefined4 *)((longlong)param_1 + 0xda4) = auStackX_8[0];
    }
    else {
      puStack_48 = &UNK_182b06a10;
      ppuStack_10 = &puStack_48;
      plStack_40 = param_1;
      FUN_1805ea1a0(0x1836eec10,param_1,&puStack_48,1);
      if (ppuStack_10 != (undefined **)0x0) {
        (**(code **)(*ppuStack_10 + 0x20))
                  (ppuStack_10,
                   CONCAT71((int7)((ulonglong)&puStack_48 >> 8),ppuStack_10 != &puStack_48));
        return;
      }
    }
  }
  return;
}

