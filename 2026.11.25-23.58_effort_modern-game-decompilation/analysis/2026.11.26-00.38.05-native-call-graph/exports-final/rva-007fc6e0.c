
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807fc6e0(longlong *param_1)

{
  char cVar1;
  float fVar2;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined *puStack_18;
  
  FUN_180d33610();
  cVar1 = func_0x000180e202f0(param_1[0x30d],0x2a);
  if ((cVar1 != '\0') || (cVar1 = func_0x000180e202f0(param_1[0x30d],0x2f), cVar1 != '\0')) {
    *(undefined1 *)(param_1 + 0x313) = 1;
  }
  if ((((char)param_1[0x313] != '\0') &&
      (cVar1 = func_0x000180e202f0(param_1[0x30d],0x2a), cVar1 == '\0')) &&
     (cVar1 = func_0x000180e202f0(param_1[0x30d],0x2f), cVar1 == '\0')) {
    uStack_28 = 0x82b540c0;
    uStack_24 = 1;
    uStack_20 = 0x21f;
    uStack_1c = 0;
    puStack_18 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_1837034e8,&uStack_28);
    *(undefined1 *)(param_1 + 0x313) = 0;
  }
  cVar1 = func_0x000180e202f0(param_1,0x11);
  if (cVar1 != '\0') {
    uStack_28 = 0x82b540c0;
    uStack_24 = 1;
    uStack_20 = 0x226;
    uStack_1c = 0;
    puStack_18 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_1837034f8,&uStack_28);
  }
  cVar1 = func_0x000180e202f0(param_1,0x9b);
  if (cVar1 != '\0') {
    uStack_28 = 0x82b540c0;
    uStack_24 = 1;
    uStack_20 = 0x22b;
    uStack_1c = 0;
    puStack_18 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183703500,&uStack_28);
  }
  fVar2 = (float)FUN_1803ba2b0(param_1[0x30d]);
  if (fVar2 == 0.0) {
    uStack_28 = 0x82b540c0;
    uStack_24 = 1;
    uStack_20 = 0x230;
    uStack_1c = 0;
    puStack_18 = &UNK_182b54190;
    (**(code **)(*param_1 + 0xd50))(param_1,_DAT_1837034ec,&uStack_28);
  }
  return;
}

