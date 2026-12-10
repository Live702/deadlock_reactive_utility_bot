
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096a00 <.text+0x95a00>:
   180096a00:	4c 8b dc             	mov    r11,rsp
   180096a03:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096a0a:	33 c0                	xor    eax,eax
   180096a0c:	48 8d 0d 35 be bc 03 	lea    rcx,[rip+0x3bcbe35]        # 0x183c62848
   180096a13:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096a17:	0f 57 c0             	xorps  xmm0,xmm0
   180096a1a:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   180096a1f:	0f 57 c9             	xorps  xmm1,xmm1
   180096a22:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096a27:	41 b8 05 00 00 00    	mov    r8d,0x5
   180096a2d:	ba ff ff ff ff       	mov    edx,0xffffffff
   180096a32:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096a37:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096a3c:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096a40:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096a44:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096a48:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096a4c:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096a50:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096a54:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096a58:	66 45 89 43 d8       	mov    WORD PTR [r11-0x28],r8w
   180096a5d:	e8 4e c9 7f 02       	call   0x1828933b0
   180096a62:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096a67:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   180096a6c:	4c 8d 0d 33 a5 92 02 	lea    r9,[rip+0x292a533]        # 0x1829c0fa6
   180096a73:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096a78:	41 b8 00 20 08 00    	mov    r8d,0x82000
   180096a7e:	c7 44 24 37 3c 00 00 	mov    DWORD PTR [rsp+0x37],0x3c
   180096a85:	00 
   180096a86:	48 8d 15 43 c2 aa 02 	lea    rdx,[rip+0x2aac243]        # 0x182b42cd0
   180096a8d:	48 8d 0d b4 bd bc 03 	lea    rcx,[rip+0x3bcbdb4]        # 0x183c62848
   180096a94:	e8 47 d6 7f 02       	call   0x1828940e0
   180096a99:	48 8d 0d c0 e3 89 02 	lea    rcx,[rip+0x289e3c0]        # 0x182934e60
   180096aa0:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096aa7:	e9 0c 6c 83 02       	jmp    0x1828cd6b8
