
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180814220 <.text+0x813220>:
   180814220:	40 53                	rex push rbx
   180814222:	48 83 ec 30          	sub    rsp,0x30
   180814226:	8b 15 d4 79 d9 03    	mov    edx,DWORD PTR [rip+0x3d979d4]        # 0x1845abc00
   18081422c:	48 8b d9             	mov    rbx,rcx
   18081422f:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180814236:	00 00 
   180814238:	b9 48 4b 00 00       	mov    ecx,0x4b48
   18081423d:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
   180814241:	8b 04 01             	mov    eax,DWORD PTR [rcx+rax*1]
   180814244:	39 05 2e 4e 45 03    	cmp    DWORD PTR [rip+0x3454e2e],eax        # 0x183c69078
   18081424a:	7f 4c                	jg     0x180814298
   18081424c:	80 3d 1d 4e 45 03 00 	cmp    BYTE PTR [rip+0x3454e1d],0x0        # 0x183c69070
   180814253:	75 36                	jne    0x18081428b
   180814255:	48 8b cb             	mov    rcx,rbx
   180814258:	c6 05 11 4e 45 03 01 	mov    BYTE PTR [rip+0x3454e11],0x1        # 0x183c69070
   18081425f:	e8 bc 63 87 00       	call   0x18108a620
   180814264:	48 8b d0             	mov    rdx,rax
   180814267:	48 8d 0d 42 4c 45 03 	lea    rcx,[rip+0x3454c42]        # 0x183c68eb0
   18081426e:	45 33 c0             	xor    r8d,r8d
   180814271:	e8 aa f9 a3 ff       	call   0x180253c20
   180814276:	48 8d 0d 23 ef 00 00 	lea    rcx,[rip+0xef23]        # 0x1808231a0
   18081427d:	c6 05 f0 4d 45 03 00 	mov    BYTE PTR [rip+0x3454df0],0x0        # 0x183c69074
   180814284:	48 89 0d dd 4d 45 03 	mov    QWORD PTR [rip+0x3454ddd],rcx        # 0x183c69068
   18081428b:	48 8d 05 1e 4c 45 03 	lea    rax,[rip+0x3454c1e]        # 0x183c68eb0
   180814292:	48 83 c4 30          	add    rsp,0x30
   180814296:	5b                   	pop    rbx
   180814297:	c3                   	ret
   180814298:	48 8d 0d d9 4d 45 03 	lea    rcx,[rip+0x3454dd9]        # 0x183c69078
   18081429f:	e8 18 90 0b 02       	call   0x1828cd2bc
   1808142a4:	83 3d cd 4d 45 03 ff 	cmp    DWORD PTR [rip+0x3454dcd],0xffffffff        # 0x183c69078
   1808142ab:	75 9f                	jne    0x18081424c
   1808142ad:	c7 44 24 28 02 00 00 	mov    DWORD PTR [rsp+0x28],0x2
   1808142b4:	00 
   1808142b5:	4c 8d 4c 24 48       	lea    r9,[rsp+0x48]
   1808142ba:	4c 8d 05 e7 2a 33 02 	lea    r8,[rip+0x2332ae7]        # 0x182b46da8
   1808142c1:	c7 44 24 20 b0 0b 00 	mov    DWORD PTR [rsp+0x20],0xbb0
   1808142c8:	00 
   1808142c9:	48 8b d3             	mov    rdx,rbx
   1808142cc:	c7 44 24 48 ad e8 45 	mov    DWORD PTR [rsp+0x48],0x8445e8ad
   1808142d3:	84 
   1808142d4:	48 8d 0d d5 4b 45 03 	lea    rcx,[rip+0x3454bd5]        # 0x183c68eb0
   1808142db:	e8 20 ac a3 ff       	call   0x18024ef00
   1808142e0:	48 8d 0d d9 18 12 02 	lea    rcx,[rip+0x21218d9]        # 0x182935bc0
   1808142e7:	e8 cc 93 0b 02       	call   0x1828cd6b8
   1808142ec:	48 8d 0d 85 4d 45 03 	lea    rcx,[rip+0x3454d85]        # 0x183c69078
   1808142f3:	e8 58 8f 0b 02       	call   0x1828cd250
   1808142f8:	e9 4f ff ff ff       	jmp    0x18081424c
