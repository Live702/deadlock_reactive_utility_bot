
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808040f0 <.text+0x8030f0>:
   1808040f0:	48 83 ec 28          	sub    rsp,0x28
   1808040f4:	8b 0d 06 7b da 03    	mov    ecx,DWORD PTR [rip+0x3da7b06]        # 0x1845abc00
   1808040fa:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180804101:	00 00 
   180804103:	ba 48 4b 00 00       	mov    edx,0x4b48
   180804108:	48 8b 04 c8          	mov    rax,QWORD PTR [rax+rcx*8]
   18080410c:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
   18080410f:	39 05 1f 48 46 03    	cmp    DWORD PTR [rip+0x346481f],eax        # 0x183c68934
   180804115:	7f 0c                	jg     0x180804123
   180804117:	48 8d 05 3a f4 ef 02 	lea    rax,[rip+0x2eff43a]        # 0x183703558
   18080411e:	48 83 c4 28          	add    rsp,0x28
   180804122:	c3                   	ret
   180804123:	48 8d 0d 0a 48 46 03 	lea    rcx,[rip+0x346480a]        # 0x183c68934
   18080412a:	e8 8d 91 0c 02       	call   0x1828cd2bc
   18080412f:	83 3d fe 47 46 03 ff 	cmp    DWORD PTR [rip+0x34647fe],0xffffffff        # 0x183c68934
   180804136:	75 df                	jne    0x180804117
   180804138:	48 8d 0d 51 25 13 02 	lea    rcx,[rip+0x2132551]        # 0x182936690
   18080413f:	e8 74 95 0c 02       	call   0x1828cd6b8
   180804144:	48 8d 0d e9 47 46 03 	lea    rcx,[rip+0x34647e9]        # 0x183c68934
   18080414b:	e8 00 91 0c 02       	call   0x1828cd250
   180804150:	48 8d 05 01 f4 ef 02 	lea    rax,[rip+0x2eff401]        # 0x183703558
   180804157:	48 83 c4 28          	add    rsp,0x28
   18080415b:	c3                   	ret
