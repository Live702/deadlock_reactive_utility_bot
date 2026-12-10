
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180609830(longlong *param_1,undefined8 param_2)

{
  uint *puVar1;
  uint uVar2;
  ulonglong uVar3;
  byte bVar4;
  char cVar5;
  code *pcVar6;
  longlong lVar7;
  ushort *puVar8;
  ulonglong uVar9;
  longlong *plVar10;
  longlong lVar11;
  undefined1 auStackX_8 [8];
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined *puStack_28;
  
  lVar11 = 0;
  uStack_38 = 0x82b042d0;
  uStack_34 = 1;
  uStack_30 = 0xbdf;
  uStack_2c = 0;
  puStack_28 = &UNK_182b044f0;
  pcVar6 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                             (&UNK_182b04508,0x1836eee30,&uStack_38);
  *(undefined1 *)((longlong)param_1 + 0xd33) = 1;
  *(undefined1 *)((longlong)param_1 + 0xd31) = 1;
  lVar7 = _DAT_183823e00;
  *(undefined4 *)(param_1 + 0x1a7) = *(undefined4 *)(_DAT_183823e00 + 0x44);
  _DAT_183bca8c8 = 0;
  uVar9 = rdtsc();
  _DAT_183bca8c0 = CONCAT44((int)((ulonglong)lVar7 >> 0x20),(int)uVar9) | uVar9 & 0xffffffff00000000
  ;
  lVar7 = FUN_1805e3060();
  puVar8 = (ushort *)(**(code **)(*param_1 + 0xd58))(param_1,auStackX_8);
  FUN_1805da5c0(param_1 + 0x18b,
                *(longlong *)(*(longlong *)(lVar7 + 8) + (ulonglong)*puVar8 * 8) + 0xa4,
                param_1 + 0x18b);
  FUN_180609430(param_1 + 0x18b,param_1 + 0x194,param_1 + 0x18b);
  uVar9 = (**(code **)(*param_1 + 0xbe0))(param_1);
  uVar2 = _DAT_183bcac5c;
  if ((char)uVar9 == '\0') {
    if (_DAT_183bcac5c != 0xffffffff) {
      uVar9 = 0;
      bVar4 = (byte)_DAT_183bcac5c;
      if (*(char *)((longlong)param_1 + 0xd34) == '\0') {
        if (_DAT_183bcac5c != _DAT_183bcac58) {
          puVar1 = (uint *)((longlong)param_1 +
                           (ulonglong)((_DAT_183bcac5c & 0xffff) >> 5) * 4 + 0xc58);
          *puVar1 = *puVar1 & ~(1 << (bVar4 & 0x1f));
          uVar9 = 0;
          if (uVar2 != _DAT_183bcac58) {
            uVar9 = (ulonglong)((uVar2 & 0xffff) >> 5);
            puVar1 = (uint *)((longlong)param_1 + uVar9 * 4 + 0xca0);
            *puVar1 = *puVar1 & ~(1 << (bVar4 & 0x1f));
          }
        }
      }
      else if (_DAT_183bcac5c != _DAT_183bcac58) {
        puVar1 = (uint *)((longlong)param_1 +
                         (ulonglong)((_DAT_183bcac5c & 0xffff) >> 5) * 4 + 0xce8);
        *puVar1 = *puVar1 & ~(1 << (bVar4 & 0x1f));
        uVar9 = 0;
        if (uVar2 != _DAT_183bcac58) {
          uVar9 = (ulonglong)((uVar2 & 0xffff) >> 5);
          puVar1 = (uint *)((longlong)param_1 + uVar9 * 4 + 0xd0c);
          *puVar1 = *puVar1 | 1 << (bVar4 & 0x1f);
        }
      }
    }
  }
  else {
    lVar7 = param_1[0x1a6];
    *(undefined1 *)(param_1 + 0x1a6) = 0;
    if (((code *)param_1[0x51] != FUN_1805e0ce0) && ((int)param_1[0x189] != 7)) {
      (**(code **)(*param_1 + 0xce0))(param_1);
    }
    if ((*(uint *)(param_1 + 0x6d) >> 4 & 1) == 0) {
      if (((((char)lVar7 == '\0') && (cVar5 = FUN_1805f4480(param_1,_DAT_183bcac5c), cVar5 == '\0'))
          && ((int)param_1[0x188] != 3)) &&
         (cVar5 = (**(code **)(*param_1 + 0xbf8))(param_1), cVar5 == '\0')) {
        (**(code **)(*param_1 + 0xd38))(param_1);
      }
      else {
        (**(code **)(*param_1 + 0xcf0))(param_1);
        (**(code **)(*(longlong *)param_1[0x1a8] + 0xd0))();
        FUN_1805e1970(param_1,0);
        if (param_1[0x1a8] != 0) {
          uVar2 = *(uint *)(param_1[0x1a8] + 0x48);
          if ((uVar2 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
            if ((uVar2 == 0xfffffffe) ||
               ((lVar7 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8),
                lVar7 == 0 ||
                (plVar10 = (longlong *)((ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar7),
                plVar10 == (longlong *)0x0)))) {
              plVar10 = (longlong *)0x0;
            }
            else if (*(uint *)(plVar10 + 2) != uVar2) {
              plVar10 = (longlong *)0x0;
            }
            if (plVar10 != (longlong *)0x0) {
              lVar11 = *plVar10;
            }
          }
          if (lVar11 != 0) {
            (**(code **)(*param_1 + 0xdc8))(param_1,param_2);
          }
        }
        (**(code **)(*param_1 + 0xc00))(param_1,param_2);
      }
    }
    else {
      (**(code **)(*param_1 + 0xd38))(param_1);
      if (param_1[0x1a8] != 0) {
        uVar2 = *(uint *)(param_1[0x1a8] + 0x48);
        if ((uVar2 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
          if ((uVar2 == 0xfffffffe) ||
             ((lVar7 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8),
              lVar7 == 0 ||
              (plVar10 = (longlong *)((ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar7),
              plVar10 == (longlong *)0x0)))) {
            plVar10 = (longlong *)0x0;
          }
          else if (*(uint *)(plVar10 + 2) != uVar2) {
            plVar10 = (longlong *)0x0;
          }
          if (plVar10 != (longlong *)0x0) {
            lVar11 = *plVar10;
          }
        }
        if (lVar11 != 0) {
          DevMsg(2,&UNK_182b04530);
          FUN_1806127e0(param_1,0);
        }
      }
    }
    *(undefined1 *)((longlong)param_1 + 0xd34) = 1;
    lVar11 = FUN_1805e3060();
    puVar8 = (ushort *)(**(code **)(*param_1 + 0xd58))(param_1,auStackX_8);
    FUN_1805da5c0(param_1 + 0x19d,
                  *(longlong *)(*(longlong *)(lVar11 + 8) + (ulonglong)*puVar8 * 8) + 0xa4,
                  param_1 + 0x19d);
    lVar11 = FUN_1805e3060();
    puVar8 = (ushort *)(**(code **)(*param_1 + 0xd58))(param_1,auStackX_8);
    FUN_1805da5c0((longlong)param_1 + 0xd0c,
                  *(longlong *)(*(longlong *)(lVar11 + 8) + (ulonglong)*puVar8 * 8) + 0xa4,
                  (longlong)param_1 + 0xd0c);
    uVar9 = (**(code **)(*param_1 + 0xc08))(param_1,param_2);
    *(undefined1 *)((longlong)param_1 + 0xd34) = 0;
  }
  uVar3 = rdtsc();
  _DAT_183bca8c0 =
       (CONCAT44((int)(uVar9 >> 0x20),(int)uVar3) | uVar3 & 0xffffffff00000000) - _DAT_183bca8c0;
  *(undefined1 *)((longlong)param_1 + 0xd33) = 0;
  (*pcVar6)();
  return;
}

