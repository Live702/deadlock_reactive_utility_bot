
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180d4d920(longlong param_1,int param_2,longlong param_3)

{
  uint uVar1;
  longlong lVar2;
  code *pcVar3;
  longlong *plVar4;
  int iVar5;
  int iVar6;
  longlong lVar7;
  uint uVar8;
  int iVar9;
  longlong lVar10;
  undefined4 auStackX_8 [2];
  undefined1 auStackX_10 [8];
  undefined *puStack_58;
  int *piStack_50;
  undefined *puStack_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  
  FUN_180a0e320(auStackX_8,
                *(undefined4 *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + 0x10) + 0x38));
  if (0 < param_2) {
    lVar7 = 0;
    lVar10 = _DAT_1839cbf50;
    do {
      uVar8 = *(uint *)(param_3 + lVar7 * 4);
      if ((uVar8 != 0xffffffff) && (lVar10 != 0)) {
        if ((uVar8 == 0xfffffffe) ||
           ((lVar2 = *(longlong *)(lVar10 + (ulonglong)((uVar8 & 0x7fff) >> 9) * 8), lVar2 == 0 ||
            (plVar4 = (longlong *)((ulonglong)(uVar8 & 0x1ff) * 0x70 + lVar2),
            plVar4 == (longlong *)0x0)))) {
          plVar4 = (longlong *)0x0;
        }
        else if (*(uint *)(plVar4 + 2) != uVar8) {
          plVar4 = (longlong *)0x0;
        }
        if ((plVar4 != (longlong *)0x0) && (*plVar4 != 0)) {
          lVar10 = *(longlong *)(*plVar4 + 0x10);
          puStack_58 = &UNK_182c23d70;
          puStack_48 = (undefined *)(ulonglong)_DAT_1829c8970;
          if (lVar10 == 0) {
            uVar8 = 0xffffffff;
          }
          else {
            uVar1 = *(uint *)(lVar10 + 0x10);
            uVar8 = 0x7fff;
            if (uVar1 != 0xffffffff) {
              uVar8 = uVar1 & 0x7fff;
            }
            uVar8 = ((uVar1 >> 0xf) - (*(uint *)(lVar10 + 0x30) & 1)) * 0x8000 | uVar8;
          }
          piStack_50 = (int *)(ulonglong)uVar8;
          if (*(char *)(param_1 + 0x70) != '\0') {
            uStack_40 = 0xdc;
            puStack_58 = &UNK_182b77c20;
            uStack_3c = 0x16;
            piStack_50 = (int *)&UNK_182c26220;
            puStack_48 = &UNK_182b77cf8;
            _Assert_ConditionFailed_Fatal__YAXAEBU_AssertCompileTimeConstantStruct_t___Z
                      (&puStack_58);
            pcVar3 = (code *)swi(3);
            (*pcVar3)();
            return;
          }
          iVar9 = 0;
          iVar5 = *(int *)(param_1 + 0x50) + -1;
          if (-1 < iVar5) {
            do {
              iVar6 = iVar5 + iVar9 >> 1;
              uVar1 = *(uint *)(*(longlong *)(param_1 + 0x58) + 8 + (longlong)iVar6 * 0x18);
              if (uVar1 == uVar8) goto LAB_180d4da9a;
              if (uVar1 < uVar8) {
                iVar9 = iVar6 + 1;
              }
              else {
                if (uVar1 <= uVar8) goto LAB_180d4da9a;
                iVar5 = iVar6 + -1;
              }
            } while (iVar9 <= iVar5);
          }
          iVar6 = iVar5 + 1;
          FUN_180d39e00((int *)(param_1 + 0x50),iVar6,&puStack_58);
LAB_180d4da9a:
          *(undefined4 *)(*(longlong *)(param_1 + 0x58) + 0x10 + (longlong)iVar6 * 0x18) =
               auStackX_8[0];
          lVar10 = _DAT_1839cbf50;
        }
      }
      lVar7 = lVar7 + 1;
    } while (lVar7 < param_2);
  }
  piStack_50 = (int *)(param_1 + 0x50);
  if (*(char *)(param_1 + 0x70) != '\0') {
    *(undefined1 *)(param_1 + 0x70) = 0;
    if (1 < *piStack_50) {
      lVar10 = (longlong)*piStack_50 * 0x18;
      lVar7 = lVar10 / 6 + (lVar10 >> 0x3f);
      puStack_58 = auStackX_10;
      FUN_180d275f0(*(longlong *)(param_1 + 0x58),*(longlong *)(param_1 + 0x58) + lVar10,
                    (lVar7 >> 2) - (lVar7 >> 0x3f),&puStack_58);
    }
  }
  return;
}

