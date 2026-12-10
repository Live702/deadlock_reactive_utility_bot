
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018060c190 <.text+0x60b190>:
   18060c190:	c6 05 49 2d 5c 03 01 	mov    BYTE PTR [rip+0x35c2d49],0x1        # 0x183bceee0
   18060c197:	c3                   	ret
   18060c198:	cc                   	int3
   18060c199:	cc                   	int3
   18060c19a:	cc                   	int3
   18060c19b:	cc                   	int3
   18060c19c:	cc                   	int3
   18060c19d:	cc                   	int3
   18060c19e:	cc                   	int3
   18060c19f:	cc                   	int3
   18060c1a0:	c2 00 00             	ret    0x0
   18060c1a3:	cc                   	int3
   18060c1a4:	cc                   	int3
   18060c1a5:	cc                   	int3
   18060c1a6:	cc                   	int3
   18060c1a7:	cc                   	int3
   18060c1a8:	cc                   	int3
   18060c1a9:	cc                   	int3
   18060c1aa:	cc                   	int3
   18060c1ab:	cc                   	int3
   18060c1ac:	cc                   	int3
   18060c1ad:	cc                   	int3
   18060c1ae:	cc                   	int3
   18060c1af:	cc                   	int3
   18060c1b0:	e9 5b b0 5b 01       	jmp    0x181bc7210
   18060c1b5:	cc                   	int3
   18060c1b6:	cc                   	int3
   18060c1b7:	cc                   	int3
   18060c1b8:	cc                   	int3
   18060c1b9:	cc                   	int3
   18060c1ba:	cc                   	int3
   18060c1bb:	cc                   	int3
   18060c1bc:	cc                   	int3
   18060c1bd:	cc                   	int3
   18060c1be:	cc                   	int3
   18060c1bf:	cc                   	int3
   18060c1c0:	c2 00 00             	ret    0x0
   18060c1c3:	cc                   	int3
   18060c1c4:	cc                   	int3
   18060c1c5:	cc                   	int3
   18060c1c6:	cc                   	int3
   18060c1c7:	cc                   	int3
   18060c1c8:	cc                   	int3
   18060c1c9:	cc                   	int3
   18060c1ca:	cc                   	int3
   18060c1cb:	cc                   	int3
   18060c1cc:	cc                   	int3
   18060c1cd:	cc                   	int3
   18060c1ce:	cc                   	int3
   18060c1cf:	cc                   	int3
   18060c1d0:	40 53                	rex push rbx
   18060c1d2:	48 83 ec 40          	sub    rsp,0x40
   18060c1d6:	8b 05 74 eb 5b 03    	mov    eax,DWORD PTR [rip+0x35beb74]        # 0x183bcad50
   18060c1dc:	48 8b d9             	mov    rbx,rcx
   18060c1df:	a8 01                	test   al,0x1
   18060c1e1:	0f 84 b4 00 00 00    	je     0x18060c29b
   18060c1e7:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   18060c1eb:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   18060c1f0:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18060c1f3:	e8 28 21 40 00       	call   0x180a0e320
   18060c1f8:	4c 8d 05 25 ef 5b 03 	lea    r8,[rip+0x35bef25]        # 0x183bcb124
   18060c1ff:	48 8d 54 24 58       	lea    rdx,[rsp+0x58]
   18060c204:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   18060c209:	e8 b2 77 c4 ff       	call   0x1802539c0
   18060c20e:	80 38 00             	cmp    BYTE PTR [rax],0x0
   18060c211:	0f 8c c9 00 00 00    	jl     0x18060c2e0
   18060c217:	e8 d4 ec 79 01       	call   0x181daaef0
   18060c21c:	84 c0                	test   al,al
   18060c21e:	0f 85 bc 00 00 00    	jne    0x18060c2e0
   18060c224:	48 8b 53 10          	mov    rdx,QWORD PTR [rbx+0x10]
   18060c228:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   18060c22d:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18060c230:	e8 eb 20 40 00       	call   0x180a0e320
   18060c235:	f3 0f 10 15 f3 b0 3c 	movss  xmm2,DWORD PTR [rip+0x23cb0f3]        # 0x1829d7330
   18060c23c:	02 
   18060c23d:	48 8d 54 24 58       	lea    rdx,[rsp+0x58]
   18060c242:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   18060c247:	e8 34 5e c4 ff       	call   0x180252080
   18060c24c:	48 8d 15 3d 81 4f 02 	lea    rdx,[rip+0x24f813d]        # 0x182b04390
   18060c253:	48 8d 4c 24 20       	lea    rcx,[rsp+0x20]
   18060c258:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18060c25c:	f3 0f 11 05 c0 ee 5b 	movss  DWORD PTR [rip+0x35beec0],xmm0        # 0x183bcb124
   18060c263:	03 
   18060c264:	c7 44 24 2c 33 33 33 	mov    DWORD PTR [rsp+0x2c],0x3f333333
   18060c26b:	3f 
   18060c26c:	c7 44 24 30 66 66 26 	mov    DWORD PTR [rsp+0x30],0x3f266666
   18060c273:	3f 
   18060c274:	66 c7 44 24 27 ff 00 	mov    WORD PTR [rsp+0x27],0xff
   18060c27b:	c7 44 24 20 ff ff ff 	mov    DWORD PTR [rsp+0x20],0xffffffff
   18060c282:	ff 
   18060c283:	66 c7 44 24 24 ff ff 	mov    WORD PTR [rsp+0x24],0xffff
   18060c28a:	c6 44 24 26 ff       	mov    BYTE PTR [rsp+0x26],0xff
   18060c28f:	c6                   	.byte 0xc6
