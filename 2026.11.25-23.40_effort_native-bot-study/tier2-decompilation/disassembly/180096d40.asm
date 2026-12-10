
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096d40 <.text+0x95d40>:
   180096d40:	4c 8b dc             	mov    r11,rsp
   180096d43:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096d4a:	33 c0                	xor    eax,eax
   180096d4c:	48 8d 0d 45 bb bc 03 	lea    rcx,[rip+0x3bcbb45]        # 0x183c62898
   180096d53:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096d57:	0f 57 c0             	xorps  xmm0,xmm0
   180096d5a:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   180096d5f:	0f 57 c9             	xorps  xmm1,xmm1
   180096d62:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096d67:	ba ff ff ff ff       	mov    edx,0xffffffff
   180096d6c:	45 33 c0             	xor    r8d,r8d
   180096d6f:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096d74:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096d79:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096d7d:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096d81:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096d85:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096d89:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096d8d:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096d91:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096d95:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096d9a:	e8 11 c6 7f 02       	call   0x1828933b0
   180096d9f:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096da4:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   180096da9:	4c 8d 0d 10 c0 aa 02 	lea    r9,[rip+0x2aac010]        # 0x182b42dc0
   180096db0:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096db5:	41 b8 00 20 08 00    	mov    r8d,0x82000
   180096dbb:	c6 44 24 37 00       	mov    BYTE PTR [rsp+0x37],0x0
   180096dc0:	48 8d 15 69 c0 aa 02 	lea    rdx,[rip+0x2aac069]        # 0x182b42e30
   180096dc7:	48 8d 0d ca ba bc 03 	lea    rcx,[rip+0x3bcbaca]        # 0x183c62898
   180096dce:	e8 0d d3 7f 02       	call   0x1828940e0
   180096dd3:	48 8d 0d 26 e1 89 02 	lea    rcx,[rip+0x289e126]        # 0x182934f00
   180096dda:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096de1:	e9 d2 68 83 02       	jmp    0x1828cd6b8
