
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180d46120(longlong param_1)

{
  longlong *plVar1;
  uint uVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  char *pcVar6;
  longlong lVar7;
  int iVar8;
  int iVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStackX_8 [8];
  undefined1 auStackX_10 [8];
  undefined1 auStackX_18 [8];
  
  FUN_18062ac80();
  FUN_180a0e320(auStackX_10,
                *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) + 0x38));
  iVar8 = *(int *)(param_1 + 0x50) + -1;
  if (-1 < iVar8) {
    lVar10 = (longlong)iVar8;
    lVar7 = lVar10 * 0x18;
    lVar11 = _DAT_1839cbf50;
    do {
      uVar2 = *(uint *)(lVar7 + 8 + *(longlong *)(param_1 + 0x58));
      if ((((uVar2 == 0xffffffff) || (lVar11 == 0)) || (uVar2 == 0xfffffffe)) ||
         (((lVar4 = *(longlong *)(lVar11 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8), lVar4 == 0 ||
           (lVar4 = (ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar4, lVar4 == 0)) ||
          (*(uint *)(lVar4 + 0x10) != uVar2)))) {
LAB_180d461ef:
        iVar9 = iVar8 + -1;
        lVar4 = lVar10 + -1;
        lVar7 = lVar7 + -0x18;
        plVar1 = (longlong *)(*(longlong *)(param_1 + 0x58) + lVar10 * 0x18);
        (**(code **)(*plVar1 + 0x20))(plVar1,0);
        iVar3 = (*(int *)(param_1 + 0x50) - iVar8) + -1;
        if (0 < iVar3) {
          FUN_18291b100(*(longlong *)(param_1 + 0x58) + (longlong)iVar8 * 0x18,
                        *(longlong *)(param_1 + 0x58) + (longlong)(iVar8 + 1) * 0x18,
                        (longlong)iVar3 * 0x18);
        }
        *(int *)(param_1 + 0x50) = *(int *)(param_1 + 0x50) + -1;
        lVar11 = _DAT_1839cbf50;
      }
      else {
        uVar5 = func_0x000180252080(auStackX_18,*(longlong *)(param_1 + 0x58) + 0x10 + lVar7,
                                    *(undefined4 *)(param_1 + 0x7c));
        pcVar6 = (char *)func_0x0001802539c0(auStackX_10,auStackX_8,uVar5);
        lVar4 = lVar10;
        iVar9 = iVar8;
        if (*pcVar6 != -1) goto LAB_180d461ef;
      }
      lVar10 = lVar4 + -1;
      lVar7 = lVar7 + -0x18;
      iVar8 = iVar9 + -1;
    } while (-1 < iVar8);
  }
  return;
}

