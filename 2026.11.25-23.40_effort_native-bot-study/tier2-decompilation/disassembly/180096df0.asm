
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096df0 <.text+0x95df0>:
   180096df0:	4c 8b dc             	mov    r11,rsp
   180096df3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096dfa:	33 c0                	xor    eax,eax
   180096dfc:	48 8d 0d 05 ba bc 03 	lea    rcx,[rip+0x3bcba05]        # 0x183c62808
   180096e03:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096e07:	0f 57 c0             	xorps  xmm0,xmm0
   180096e0a:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   180096e0f:	0f 57 c9             	xorps  xmm1,xmm1
   180096e12:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096e17:	41 b8 05 00 00 00    	mov    r8d,0x5
   180096e1d:	ba ff ff ff ff       	mov    edx,0xffffffff
   180096e22:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096e27:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096e2c:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096e30:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096e34:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096e38:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096e3c:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096e40:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096e44:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096e48:	66 45 89 43 d8       	mov    WORD PTR [r11-0x28],r8w
   180096e4d:	e8 5e c5 7f 02       	call   0x1828933b0
   180096e52:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096e57:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   180096e5c:	4c 8d 0d 43 a1 92 02 	lea    r9,[rip+0x292a143]        # 0x1829c0fa6
   180096e63:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096e68:	41 b8 00 20 08 00    	mov    r8d,0x82000
   180096e6e:	c7 44 24 37 14 00 00 	mov    DWORD PTR [rsp+0x37],0x14
   180096e75:	00 
   180096e76:	48 8d 15 4b bd aa 02 	lea    rdx,[rip+0x2aabd4b]        # 0x182b42bc8
   180096e7d:	48 8d 0d 84 b9 bc 03 	lea    rcx,[rip+0x3bcb984]        # 0x183c62808
   180096e84:	e8 57 d2 7f 02       	call   0x1828940e0
   180096e89:	48 8d 0d 90 e0 89 02 	lea    rcx,[rip+0x289e090]        # 0x182934f20
   180096e90:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096e97:	e9 1c 68 83 02       	jmp    0x1828cd6b8
