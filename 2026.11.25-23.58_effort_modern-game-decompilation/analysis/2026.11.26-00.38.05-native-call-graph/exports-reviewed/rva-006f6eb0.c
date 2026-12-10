
void FUN_1806f6eb0(longlong param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  int iVar1;
  undefined8 uVar2;
  char cVar3;
  longlong lVar4;
  undefined *puVar5;
  undefined8 uStackX_8;
  undefined8 uStackX_18;
  
  cVar3 = func_0x000180e1fe20(*(undefined8 *)(param_1 + 0x38),0x100000000);
  if (cVar3 != '\0') {
    puVar5 = &UNK_1829c0fa6;
    if ((undefined *)*param_2 != (undefined *)0x0) {
      puVar5 = (undefined *)*param_2;
    }
    FUN_180622270(*(undefined8 *)(param_1 + 0x38),1,&UNK_182b204d0,puVar5);
  }
  lVar4 = *(longlong *)(param_1 + 0x60);
  uVar2 = *param_4;
  if (lVar4 != 0) {
    iVar1 = *(int *)(param_1 + 0x48);
    if (((-1 < iVar1) && (iVar1 < *(int *)(lVar4 + 0x10))) &&
       (lVar4 = (longlong)iVar1 * 0x30 + *(longlong *)(lVar4 + 8), lVar4 != 0)) {
      FUN_18060a330(*(undefined8 *)(param_1 + 0x38),lVar4,2);
      func_0x000180607a20(*(undefined8 *)(param_1 + 0x38));
    }
  }
  uStackX_8 = uVar2;
  (**(code **)(**(longlong **)(param_1 + 0x38) + 0xcb0))
            (*(longlong **)(param_1 + 0x38),&uStackX_8,1);
  (**(code **)(**(longlong **)(param_1 + 0x38) + 0xd60))();
  uStackX_8 = *param_4;
  uStackX_18 = *param_3;
  FUN_1806ef5c0(param_1,param_2,&uStackX_18,&uStackX_8,0);
  return;
}

