
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180848cc0(longlong *param_1,undefined8 *param_2,undefined4 param_3)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined *puStack_68;
  undefined8 uStack_60;
  undefined *puStack_58;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined *puStack_38;
  
  cVar2 = (**(code **)(*(longlong *)param_1[0x30d] + 0x530))();
  if (cVar2 == '\0') {
    uStack_60 = 0x54b;
  }
  else {
    if (*(char *)(_DAT_183c627a0 + 0x58) != '\0') {
      uVar4 = (**(code **)(*param_1 + 0x5c8))(param_1,&puStack_68);
      uVar1 = _DAT_1829d7380;
      FUN_181dacbc0(uVar4,param_2,0xff,0xff,0,100,1,_DAT_1829d7380);
      FUN_181dbb1b0(param_2,_DAT_182abe108,0xff,0xff,0,1,uVar1);
    }
    puStack_68 = (undefined *)*param_2;
    uStack_60 = CONCAT44(uStack_60._4_4_,*(undefined4 *)(param_2 + 1));
    iVar3 = FUN_1807dfed0(param_1,&puStack_68,param_3,*(undefined4 *)(param_1[100] + 0xc8c));
    if (iVar3 == 0) {
      uStack_60 = 0x55b;
      puStack_68 = &UNK_182b540c0;
      puStack_58 = &UNK_182b54320;
      uStack_48 = 0x82b540c0;
      uStack_44 = 1;
      uStack_40 = 0x55b;
      uStack_3c = 0;
      puStack_38 = &UNK_182b54320;
      (**(code **)(*param_1 + 0xd68))(param_1,8,&uStack_48);
      return;
    }
    if (1 < iVar3 - 1U) {
      return;
    }
    uStack_60 = 0x563;
  }
  puStack_68 = &UNK_182b540c0;
  puStack_58 = &UNK_182b54320;
  puStack_38 = &UNK_182b54320;
  uStack_48 = 0x82b540c0;
  uStack_44 = 1;
  uStack_40 = (undefined4)uStack_60;
  uStack_3c = 0;
  FUN_180615e90(param_1,0,&uStack_48);
  return;
}

