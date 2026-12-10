
void FUN_1807aa970(longlong param_1,longlong param_2,short param_3)

{
  undefined4 uVar1;
  char cVar2;
  undefined4 *puVar3;
  undefined1 auStackX_8 [16];
  undefined1 auStackX_18 [16];
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined *puStack_18;
  
  if (param_3 == 0) {
    uVar1 = *(undefined4 *)(param_2 + 8);
    FUN_180a0e320(auStackX_8,*(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x38));
    puVar3 = (undefined4 *)func_0x000180252080(auStackX_18,auStackX_8,uVar1);
    *(undefined4 *)(param_1 + 0xf74) = *puVar3;
    return;
  }
  if (param_3 == 1) {
    cVar2 = FUN_1805f9270();
    if (cVar2 != '\0') {
      puStack_18 = &UNK_182b542a0;
      uStack_28 = 0x82b540c0;
      uStack_24 = 1;
      uStack_20 = 0x385;
      uStack_1c = 0;
      FUN_180615e90(param_1,0,&uStack_28);
      return;
    }
  }
  return;
}

