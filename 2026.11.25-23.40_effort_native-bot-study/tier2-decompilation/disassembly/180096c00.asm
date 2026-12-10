
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096c00 <.text+0x95c00>:
   180096c00:	4c 8b dc             	mov    r11,rsp
   180096c03:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096c0a:	f3 0f 10 15 96 07 94 	movss  xmm2,DWORD PTR [rip+0x2940796]        # 0x1829d73a8
   180096c11:	02 
   180096c12:	48 8d 15 ff bb aa 02 	lea    rdx,[rip+0x2aabbff]        # 0x182b42818
   180096c19:	33 c0                	xor    eax,eax
   180096c1b:	48 8d 0d 56 bb bc 03 	lea    rcx,[rip+0x3bcbb56]        # 0x183c62778
   180096c22:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096c26:	0f 57 c0             	xorps  xmm0,xmm0
   180096c29:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   180096c2e:	0f 57 c9             	xorps  xmm1,xmm1
   180096c31:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096c35:	41 b9 00 20 08 00    	mov    r9d,0x82000
   180096c3b:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096c40:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096c45:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096c4a:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096c4e:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096c52:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096c56:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096c5a:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096c5e:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096c62:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096c66:	b8 09 00 00 00       	mov    eax,0x9
   180096c6b:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096c70:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096c75:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180096c7a:	48 8d 05 6f bb aa 02 	lea    rax,[rip+0x2aabb6f]        # 0x182b427f0
   180096c81:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096c86:	e8 45 48 1b 00       	call   0x18024b4d0
   180096c8b:	48 8d 0d 2e e2 89 02 	lea    rcx,[rip+0x289e22e]        # 0x182934ec0
   180096c92:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096c99:	e9 1a 6a 83 02       	jmp    0x1828cd6b8
