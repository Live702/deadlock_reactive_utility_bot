
undefined8 FUN_180d48580(longlong *param_1,int *param_2)

{
  undefined8 uVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  undefined4 uVar5;
  
  uVar5 = (**(code **)(*param_1 + 0x1028))();
  iVar3 = 0;
  if (0 < *param_2) {
    lVar4 = 0;
    do {
      uVar1 = *(undefined8 *)(lVar4 + *(longlong *)(param_2 + 2));
      cVar2 = (**(code **)(*param_1 + 0x1030))(param_1,uVar1,uVar5);
      if (cVar2 != '\0') {
        return uVar1;
      }
      iVar3 = iVar3 + 1;
      lVar4 = lVar4 + 0x10;
    } while (iVar3 < *param_2);
  }
  return **(undefined8 **)(param_2 + 2);
}

