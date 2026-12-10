
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096b50 <.text+0x95b50>:
   180096b50:	4c 8b dc             	mov    r11,rsp
   180096b53:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096b5a:	33 c0                	xor    eax,eax
   180096b5c:	48 8d 0d b5 bc bc 03 	lea    rcx,[rip+0x3bcbcb5]        # 0x183c62818
   180096b63:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096b67:	0f 57 c0             	xorps  xmm0,xmm0
   180096b6a:	66 89 44 24 35       	mov    WORD PTR [rsp+0x35],ax
   180096b6f:	0f 57 c9             	xorps  xmm1,xmm1
   180096b72:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096b77:	41 b8 05 00 00 00    	mov    r8d,0x5
   180096b7d:	ba ff ff ff ff       	mov    edx,0xffffffff
   180096b82:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096b87:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096b8c:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096b90:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096b94:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096b98:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096b9c:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096ba0:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096ba4:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096ba8:	66 45 89 43 d8       	mov    WORD PTR [r11-0x28],r8w
   180096bad:	e8 fe c7 7f 02       	call   0x1828933b0
   180096bb2:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096bb7:	c6 44 24 34 01       	mov    BYTE PTR [rsp+0x34],0x1
   180096bbc:	4c 8d 0d e3 a3 92 02 	lea    r9,[rip+0x292a3e3]        # 0x1829c0fa6
   180096bc3:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096bc8:	41 b8 00 20 08 00    	mov    r8d,0x82000
   180096bce:	c7 44 24 37 1e 00 00 	mov    DWORD PTR [rsp+0x37],0x1e
   180096bd5:	00 
   180096bd6:	48 8d 15 13 c0 aa 02 	lea    rdx,[rip+0x2aac013]        # 0x182b42bf0
   180096bdd:	48 8d 0d 34 bc bc 03 	lea    rcx,[rip+0x3bcbc34]        # 0x183c62818
   180096be4:	e8 f7 d4 7f 02       	call   0x1828940e0
   180096be9:	48 8d 0d b0 e2 89 02 	lea    rcx,[rip+0x289e2b0]        # 0x182934ea0
   180096bf0:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096bf7:	e9 bc 6a 83 02       	jmp    0x1828cd6b8
