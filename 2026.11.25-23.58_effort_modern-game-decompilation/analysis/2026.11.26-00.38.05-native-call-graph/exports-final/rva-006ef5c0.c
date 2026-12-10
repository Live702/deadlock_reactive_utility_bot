
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ef5c0(longlong param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined *puVar5;
  undefined8 uStackX_8;
  char *pcStackX_10;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined2 uStack_28;
  
  (**(code **)(**(longlong **)(param_1 + 0x38) + 0xc20))
            (*(longlong **)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x60),param_2);
  FUN_180a0e320(&uStackX_8,
                *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) + 0x38));
  *(undefined4 *)(param_1 + 0x50) = (undefined4)uStackX_8;
  *(undefined4 *)(param_1 + 0x54) = (undefined4)uStackX_8;
  *(undefined2 *)(param_1 + 0x5a) = 0;
  *(undefined8 *)(param_1 + 0x70) = *param_3;
  *(undefined8 *)(param_1 + 0x78) = *param_4;
  *(undefined8 *)(param_1 + 0x48) = 0;
  *(undefined4 *)(param_1 + 0x5c) = 0;
  *(undefined8 **)(param_1 + 0x60) = param_2;
  *(undefined8 *)(param_1 + 0x68) = _DAT_183c325a0;
  pcStackX_10 = (char *)0x0;
  cVar2 = func_0x000180e1fe20(*(undefined8 *)(param_1 + 0x38),0x100000000);
  if (cVar2 != '\0') {
    if ((pcStackX_10 == (char *)0x0) || (*pcStackX_10 == '\0')) {
      puVar5 = &UNK_1829c0fa6;
      if ((undefined *)*param_2 != (undefined *)0x0) {
        puVar5 = (undefined *)*param_2;
      }
      FUN_180622270(*(undefined8 *)(param_1 + 0x38),1,&UNK_182b20568,puVar5);
    }
    else {
      puVar5 = &UNK_1829c0fa6;
      if ((undefined *)*param_2 != (undefined *)0x0) {
        puVar5 = (undefined *)*param_2;
      }
      FUN_180622270(*(undefined8 *)(param_1 + 0x38),1,&UNK_182b20550,puVar5,pcStackX_10);
    }
  }
  plVar3 = (longlong *)FUN_181ba8330(*(undefined8 *)(param_1 + 0x38));
  cVar2 = (**(code **)(*plVar3 + 0xd0))(plVar3);
  if (cVar2 == '\x02') {
    uVar4 = func_0x000181ba7b10(*(undefined8 *)(param_1 + 0x38));
    puVar5 = &UNK_1829c0fa6;
    if ((param_2 != (undefined8 *)0x0) && ((undefined *)*param_2 != (undefined *)0x0)) {
      puVar5 = (undefined *)*param_2;
    }
    uStackX_8 = _MakeGlobalSymbol(puVar5);
    func_0x000180612750(uVar4,&uStackX_8);
  }
  (**(code **)(**(longlong **)(param_1 + 0x38) + 0xc28))();
  (**(code **)(**(longlong **)(param_1 + 0x38) + 0xc30))();
  if ((*(char *)(_DAT_183c32830 + 0x58) == '\0') &&
     (((lVar1 = *(longlong *)(param_1 + 0x38), *(char *)(lVar1 + 0xd31) == '\0' &&
       (*(char *)(lVar1 + 0xd32) == '\0')) || (*(char *)(lVar1 + 0xd48) != '\0')))) {
    uStack_48 = 0;
    uStack_40 = 0;
    uStack_28 = 0xffff;
    uStack_38 = 0;
    uStack_30 = 0;
    FUN_1805de790(lVar1,0,&uStack_48);
    if (*(char *)(_DAT_183c32840 + 0x58) == '\0') {
      FUN_180609830(*(undefined8 *)(param_1 + 0x38),&uStack_48);
    }
    else {
      FUN_180609cb0();
    }
  }
  if (pcStackX_10 != (char *)0x0) {
    _FreeMemoryBlock_CUtlString__AEAAXXZ(&pcStackX_10);
  }
  return;
}

