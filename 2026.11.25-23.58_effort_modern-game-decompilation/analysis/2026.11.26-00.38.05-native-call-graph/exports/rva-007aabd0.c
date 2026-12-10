
undefined8 FUN_1807aabd0(longlong *param_1,longlong param_2,short param_3)

{
  undefined4 uVar1;
  int iVar2;
  bool bVar3;
  char cVar4;
  undefined8 in_RAX;
  longlong lVar5;
  undefined8 uVar6;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined *puStack_48;
  undefined8 uStack_40;
  undefined *puStack_38;
  undefined8 uStack_30;
  undefined *puStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined *puStack_18;
  
  if (param_3 == 0) {
    cVar4 = func_0x000180e202f0(param_1[0x30d],0x59);
    if (cVar4 != '\0') {
      param_1[0x2e7] = param_1[0x2e7] | 0x1000000000000;
    }
    lVar5 = func_0x0001805efdd0(param_1);
    if (lVar5 != 0) {
      uVar1 = *(undefined4 *)(param_2 + 8);
      FUN_1807febc0(param_1[0x30e],&uStack_58,lVar5);
      uStack_30 = CONCAT44(uStack_30._4_4_,uStack_50);
      uVar6 = FUN_180848cc0(param_1,&puStack_38,uVar1);
      return uVar6;
    }
    uStack_30 = 0x2cb;
    puStack_38 = &UNK_182b540c0;
    puStack_28 = &UNK_182b541a8;
    uStack_58 = 0x82b540c0;
    uStack_54 = 1;
    uStack_50 = 0x2cb;
    uStack_4c = 0;
    puStack_48 = &UNK_182b541a8;
    in_RAX = (**(code **)(*param_1 + 0xd68))(param_1,5,&uStack_58);
  }
  else if (param_3 == 1) {
    cVar4 = func_0x000180e202f0(param_1[0x30d],0x59);
    if (cVar4 != '\0') {
      uStack_30 = 0x2d0;
      puStack_38 = &UNK_182b540c0;
      puStack_28 = &UNK_182b541a8;
      puStack_48 = &UNK_182b541a8;
      uStack_58 = 0x82b540c0;
      uStack_54 = 1;
      uStack_50 = 0x2d0;
      uStack_4c = 0;
      FUN_180615e90(param_1,0,&uStack_58);
    }
    iVar2 = (int)param_1[0x2b7];
    bVar3 = false;
    if (iVar2 == 1) {
      uVar6 = 0;
    }
    else {
      if (iVar2 != 3) {
        uStack_40 = 0xc49;
        puStack_38 = &UNK_182c24ff0;
        puStack_48 = &UNK_182c24c40;
        puStack_18 = &UNK_182c24ff0;
        puStack_28 = &UNK_182c24c40;
        uStack_20 = 0xc49;
        uStack_1c = 0;
        FUN_180615e90(param_1,0,&puStack_28);
      }
      bVar3 = iVar2 == 3;
      *(undefined4 *)(param_1 + 0x2b7) = 0;
      uVar6 = 1;
    }
    if (bVar3) {
      puStack_38 = &UNK_182c24fd8;
      uStack_40 = 0xc32;
      puStack_48 = &UNK_182c24c40;
      puStack_18 = &UNK_182c24fd8;
      puStack_28 = &UNK_182c24c40;
      uStack_20 = 0xc32;
      uStack_1c = 0;
      (**(code **)(*param_1 + 0xd68))(param_1,8,&puStack_28);
    }
    return uVar6;
  }
  return in_RAX;
}

