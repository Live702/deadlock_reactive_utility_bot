
void FUN_18060a330(longlong *param_1,longlong *param_2,undefined2 param_3)

{
  uint uVar1;
  longlong lVar2;
  longlong lVar3;
  int iVar4;
  ulonglong uVar5;
  uint uVar6;
  longlong lVar7;
  uint uVar8;
  uint uVar9;
  longlong lVar10;
  
  lVar2 = *param_2;
  lVar3 = (**(code **)(*param_1 + 0xc60))();
  lVar7 = 0;
  uVar8 = 0;
  if (lVar2 != 0) {
    uVar8 = *(uint *)(lVar2 + -4);
  }
  if (*(int *)(lVar3 + 0x10) != 0) {
    lVar10 = 0;
    if ((*(uint *)(lVar3 + 4) & 0x7fffffff) != 0) {
      lVar10 = *(longlong *)(lVar3 + 8);
    }
    uVar9 = *(int *)(lVar3 + 0x14) - 1;
    uVar6 = uVar9 & uVar8;
    uVar5 = (ulonglong)uVar6;
    uVar1 = *(uint *)(lVar10 + uVar5 * 0x18);
    if ((uVar1 & uVar9 | (int)uVar1 >> 0x1f) == uVar6) {
      do {
        iVar4 = (int)uVar5;
        uVar1 = *(uint *)(lVar10 + uVar5 * 0x18);
        if ((uVar1 & uVar9 | (int)uVar1 >> 0x1f) == uVar6) {
          if ((((uVar1 ^ uVar8) & 0x3fffffff) == 0) &&
             (*(longlong *)(lVar10 + uVar5 * 0x18 + 8) == lVar2)) {
            if (iVar4 == -1) {
              return;
            }
            if ((*(uint *)(lVar3 + 4) & 0x7fffffff) != 0) {
              lVar7 = *(longlong *)(lVar3 + 8);
            }
            (**(code **)(lVar7 + 0x10 + (longlong)iVar4 * 0x18))(param_1,param_2,param_3);
            return;
          }
          if ((uVar1 >> 0x1e & 1) != 0) {
            return;
          }
        }
        uVar5 = (ulonglong)(iVar4 + 1U & uVar9);
      } while( true );
    }
  }
  return;
}

