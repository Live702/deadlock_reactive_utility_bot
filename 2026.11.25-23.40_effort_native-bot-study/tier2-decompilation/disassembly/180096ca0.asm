
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096ca0 <.text+0x95ca0>:
   180096ca0:	4c 8b dc             	mov    r11,rsp
   180096ca3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   180096caa:	f3 0f 10 15 9e 34 ac 	movss  xmm2,DWORD PTR [rip+0x2ac349e]        # 0x182b5a150
   180096cb1:	02 
   180096cb2:	48 8d 15 2f bc aa 02 	lea    rdx,[rip+0x2aabc2f]        # 0x182b428e8
   180096cb9:	33 c0                	xor    eax,eax
   180096cbb:	48 8d 0d c6 ba bc 03 	lea    rcx,[rip+0x3bcbac6]        # 0x183c62788
   180096cc2:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096cc6:	0f 57 c0             	xorps  xmm0,xmm0
   180096cc9:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   180096cce:	0f 57 c9             	xorps  xmm1,xmm1
   180096cd1:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096cd5:	41 b9 00 20 08 00    	mov    r9d,0x82000
   180096cdb:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096ce0:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096ce5:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   180096cea:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   180096cee:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096cf2:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096cf6:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096cfa:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096cfe:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096d02:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096d06:	b8 09 00 00 00       	mov    eax,0x9
   180096d0b:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096d10:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096d15:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180096d1a:	48 8d 05 1f bb aa 02 	lea    rax,[rip+0x2aabb1f]        # 0x182b42840
   180096d21:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096d26:	e8 a5 47 1b 00       	call   0x18024b4d0
   180096d2b:	48 8d 0d ae e1 89 02 	lea    rcx,[rip+0x289e1ae]        # 0x182934ee0
   180096d32:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096d39:	e9 7a 69 83 02       	jmp    0x1828cd6b8
