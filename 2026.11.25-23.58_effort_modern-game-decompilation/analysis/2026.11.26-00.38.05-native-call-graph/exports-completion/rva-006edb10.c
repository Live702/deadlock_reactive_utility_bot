
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1806edb10(longlong *param_1,longlong *param_2)

{
  uint uVar1;
  int iVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong lVar5;
  uint uVar6;
  uint uVar7;
  longlong lStackX_8;
  
  lVar5 = *param_2;
  lStackX_8 = lVar5;
  lVar3 = (**(code **)(*param_1 + 0xd88))();
  if ((lVar5 == _DAT_183c325a0) || (lVar5 == 0)) {
    return 0;
  }
  if ((lVar3 != 0) && (iVar2 = FUN_1806e2e10(lVar3,&lStackX_8), iVar2 != -1)) {
    if ((*(uint *)(lVar3 + 4) & 0x7fffffff) == 0) {
      return *(undefined8 *)((longlong)iVar2 * 0x18 + 0x10);
    }
    return *(undefined8 *)(*(longlong *)(lVar3 + 8) + 0x10 + (longlong)iVar2 * 0x18);
  }
  if (_DAT_1836fa158 != 0) {
    lVar3 = _DAT_1836fa150;
    if ((_DAT_1836fa14c & 0x7fffffff) == 0) {
      lVar3 = 0;
    }
    uVar7 = _DAT_1836fa15c - 1;
    uVar6 = uVar7 & *(uint *)(lVar5 + -4);
    uVar4 = (ulonglong)uVar6;
    uVar1 = *(uint *)(lVar3 + uVar4 * 0x18);
    if ((uVar1 & uVar7 | (int)uVar1 >> 0x1f) == uVar6) {
      do {
        iVar2 = (int)uVar4;
        uVar1 = *(uint *)(lVar3 + uVar4 * 0x18);
        if ((uVar1 & uVar7 | (int)uVar1 >> 0x1f) == uVar6) {
          if ((((uVar1 ^ *(uint *)(lVar5 + -4)) & 0x3fffffff) == 0) &&
             (*(longlong *)(lVar3 + uVar4 * 0x18 + 8) == lVar5)) {
            if (iVar2 != -1) {
              lVar5 = _DAT_1836fa150;
              if ((_DAT_1836fa14c & 0x7fffffff) == 0) {
                lVar5 = 0;
              }
              return *(undefined8 *)(lVar5 + 0x10 + (longlong)iVar2 * 0x18);
            }
            break;
          }
          if ((uVar1 >> 0x1e & 1) != 0) break;
        }
        uVar4 = (ulonglong)(iVar2 + 1U & uVar7);
      } while( true );
    }
  }
  if (DAT_1836fa1f8 == '\0') {
    _DevMsg__YAXPEBDZZ(&UNK_182b203e0,lVar5);
  }
  return 0;
}

