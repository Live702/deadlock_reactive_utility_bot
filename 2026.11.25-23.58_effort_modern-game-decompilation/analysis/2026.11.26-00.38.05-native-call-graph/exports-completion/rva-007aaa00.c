
void FUN_1807aaa00(longlong param_1,undefined8 param_2,short param_3)

{
  char cVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined4 auStackX_18 [4];
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined *puStack_18;
  
  if ((param_3 == 0) && (lVar3 = *(longlong *)(param_1 + 0x1868) + 0x10e0, lVar3 != 0)) {
    plVar2 = (longlong *)FUN_180542580(lVar3,*(undefined2 *)(param_1 + 0x1890));
    if (plVar2 != (longlong *)0x0) {
      lVar3 = func_0x000180bb7e10(*(undefined2 *)((longlong)plVar2 + 0x644));
      cVar1 = (**(code **)(*plVar2 + 0x970))(plVar2);
      if (cVar1 == '\0') {
        *(ulonglong *)(param_1 + 0x1738) =
             *(ulonglong *)(param_1 + 0x1738) | *(ulonglong *)(lVar3 + 0x10);
      }
      else {
        *(ulonglong *)(param_1 + 0x1730) =
             *(ulonglong *)(lVar3 + 0x10) | *(ulonglong *)(param_1 + 0x1730) | 1;
      }
    }
    *(undefined2 *)(param_1 + 0x1892) = *(undefined2 *)(param_1 + 0x1890);
    FUN_180a0e320(auStackX_18,*(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x38));
    *(undefined4 *)(param_1 + 0x1880) = auStackX_18[0];
    *(undefined2 *)(param_1 + 0x1890) = 0xffff;
    puStack_18 = &UNK_182b542c0;
    uStack_28 = 0x82b540c0;
    uStack_24 = 1;
    uStack_20 = 0x3a8;
    uStack_1c = 0;
    FUN_180615e90(param_1,0,&uStack_28);
  }
  return;
}

