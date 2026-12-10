
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806edc90(longlong param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined *puVar4;
  longlong lStackX_10;
  undefined1 auStackX_18 [8];
  
  lStackX_10 = *param_2;
  plVar1 = (longlong *)FUN_1805f7340(param_1,auStackX_18,&lStackX_10);
  lStackX_10 = *plVar1;
  *param_3 = lStackX_10;
  lVar2 = FUN_1806edb10(param_1,&lStackX_10);
  if (lVar2 == 0) {
    puVar4 = &UNK_1829c0fa6;
    if ((undefined *)*param_3 != (undefined *)0x0) {
      puVar4 = (undefined *)*param_3;
    }
    uVar3 = func_0x0001824bdcb0(*(undefined8 *)(param_1 + 0x10));
    _DevMsg__YAXPEBDZZ(&UNK_182b20118,uVar3,puVar4);
    lStackX_10 = _DAT_183c325d8;
    *param_3 = _DAT_183c325d8;
    FUN_1806edb10(param_1,&lStackX_10);
  }
  return;
}

