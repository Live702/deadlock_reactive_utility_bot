
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806ee210 <.text+0x6ed210>:
   1806ee210:	40 53                	rex push rbx
   1806ee212:	55                   	push   rbp
   1806ee213:	57                   	push   rdi
   1806ee214:	41 54                	push   r12
   1806ee216:	41 55                	push   r13
   1806ee218:	41 56                	push   r14
   1806ee21a:	41 57                	push   r15
   1806ee21c:	48 83 ec 20          	sub    rsp,0x20
   1806ee220:	83 79 48 00          	cmp    DWORD PTR [rcx+0x48],0x0
   1806ee224:	45 0f b6 f8          	movzx  r15d,r8b
   1806ee228:	4c 8b 71 38          	mov    r14,QWORD PTR [rcx+0x38]
   1806ee22c:	48 8b e9             	mov    rbp,rcx
   1806ee22f:	48 63 fa             	movsxd rdi,edx
   1806ee232:	75 1d                	jne    0x1806ee251
   1806ee234:	48 8b 41 60          	mov    rax,QWORD PTR [rcx+0x60]
   1806ee238:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1806ee23d:	49 8b ce             	mov    rcx,r14
   1806ee240:	4c 8b 08             	mov    r9,QWORD PTR [rax]
   1806ee243:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1806ee246:	4c 89 4c 24 60       	mov    QWORD PTR [rsp+0x60],r9
   1806ee24b:	ff 90 40 0c 00 00    	call   QWORD PTR [rax+0xc40]
   1806ee251:	48 6b cf 38          	imul   rcx,rdi,0x38
   1806ee255:	4c 8d 2d 0c 46 54 03 	lea    r13,[rip+0x354460c]        # 0x183c32868
   1806ee25c:	48 89 74 24 70       	mov    QWORD PTR [rsp+0x70],rsi
   1806ee261:	33 c0                	xor    eax,eax
   1806ee263:	4c 8b e7             	mov    r12,rdi
   1806ee266:	42 89 44 29 08       	mov    DWORD PTR [rcx+r13*1+0x8],eax
   1806ee26b:	0f 31                	rdtsc
   1806ee26d:	48 c1 e2 20          	shl    rdx,0x20
   1806ee271:	48 0b c2             	or     rax,rdx
   1806ee274:	4a 89 04 29          	mov    QWORD PTR [rcx+r13*1],rax
   1806ee278:	48 8b 55 60          	mov    rdx,QWORD PTR [rbp+0x60]
   1806ee27c:	4c 63 4d 48          	movsxd r9,DWORD PTR [rbp+0x48]
   1806ee280:	48 85 d2             	test   rdx,rdx
   1806ee283:	0f 84 1d 01 00 00    	je     0x1806ee3a6
   1806ee289:	45 85 c9             	test   r9d,r9d
   1806ee28c:	0f 88 14 01 00 00    	js     0x1806ee3a6
   1806ee292:	44 3b 4a 10          	cmp    r9d,DWORD PTR [rdx+0x10]
   1806ee296:	0f 8d 0a 01 00 00    	jge    0x1806ee3a6
   1806ee29c:	4b 8d 34 49          	lea    rsi,[r9+r9*2]
   1806ee2a0:	48 c1 e6 04          	shl    rsi,0x4
   1806ee2a4:	48 03 72 08          	add    rsi,QWORD PTR [rdx+0x8]
   1806ee2a8:	0f 84 f8 00 00 00    	je     0x1806ee3a6
   1806ee2ae:	48 8d 3d f1 2c 2d 02 	lea    rdi,[rip+0x22d2cf1]        # 0x1829c0fa6
   1806ee2b5:	45 84 ff             	test   r15b,r15b
   1806ee2b8:	74 0f                	je     0x1806ee2c9
   1806ee2ba:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1806ee2bd:	48 8b df             	mov    rbx,rdi
   1806ee2c0:	48 85 c0             	test   rax,rax
   1806ee2c3:	48 0f 45 d8          	cmovne rbx,rax
   1806ee2c7:	eb 07                	jmp    0x1806ee2d0
   1806ee2c9:	48 8d 1d e8 21 43 02 	lea    rbx,[rip+0x24321e8]        # 0x182b204b8
   1806ee2d0:	49 6b c4 38          	imul   rax,r12,0x38
   1806ee2d4:	48 8d 0d 75 45 54 03 	lea    rcx,[rip+0x3544575]        # 0x183c32850
   1806ee2db:	48 ba 00 00 00 00 01 	movabs rdx,0x100000000
   1806ee2e2:	00 00 00 
   1806ee2e5:	48 89 1c 08          	mov    QWORD PTR [rax+rcx*1],rbx
   1806ee2e9:	49 8b ce             	mov    rcx,r14
   1806ee2ec:	e8 2f 1b 73 00       	call   0x180e1fe20
   1806ee2f1:	84 c0                	test   al,al
   1806ee2f3:	74 17                	je     0x1806ee30c
   1806ee2f5:	4c 8b cb             	mov    r9,rbx
   1806ee2f8:	4c 8d 05 c1 21 43 02 	lea    r8,[rip+0x24321c1]        # 0x182b204c0
   1806ee2ff:	ba 01 00 00 00       	mov    edx,0x1
   1806ee304:	49 8b ce             	mov    rcx,r14
   1806ee307:	e8 64 3f f3 ff       	call   0x180622270
   1806ee30c:	33 c0                	xor    eax,eax
   1806ee30e:	c7 45 4c 01 00 00 00 	mov    DWORD PTR [rbp+0x4c],0x1
   1806ee315:	66 89 45 58          	mov    WORD PTR [rbp+0x58],ax
   1806ee319:	48 8d 4c 24 68       	lea    rcx,[rsp+0x68]
   1806ee31e:	48 8b 45 38          	mov    rax,QWORD PTR [rbp+0x38]
   1806ee322:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   1806ee326:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1806ee329:	e8 f2 ff 31 00       	call   0x180a0e320
   1806ee32e:	f3 0f 10 44 24 68    	movss  xmm0,DWORD PTR [rsp+0x68]
   1806ee334:	49 8b ce             	mov    rcx,r14
   1806ee337:	f3 0f 11 45 54       	movss  DWORD PTR [rbp+0x54],xmm0
   1806ee33c:	e8 ef 9f 4b 01       	call   0x181ba8330
   1806ee341:	48 8b c8             	mov    rcx,rax
   1806ee344:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1806ee347:	ff 92 d0 00 00 00    	call   QWORD PTR [rdx+0xd0]
   1806ee34d:	3c 02                	cmp    al,0x2
   1806ee34f:	75 30                	jne    0x1806ee381
   1806ee351:	49 8b ce             	mov    rcx,r14
   1806ee354:	e8 b7 97 4b 01       	call   0x181ba7b10
   1806ee359:	4c 8b 06             	mov    r8,QWORD PTR [rsi]
   1806ee35c:	48 8b d8             	mov    rbx,rax
   1806ee35f:	4d 85 c0             	test   r8,r8
   1806ee362:	49 0f 45 f8          	cmovne rdi,r8
   1806ee366:	48 8b cf             	mov    rcx,rdi
   1806ee369:	ff 15 71 4f 2b 02    	call   QWORD PTR [rip+0x22b4f71]        # 0x1829a32e0
   1806ee36f:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1806ee374:	48 8b cb             	mov    rcx,rbx
   1806ee377:	48 89 44 24 60       	mov    QWORD PTR [rsp+0x60],rax
   1806ee37c:	e8 df 43 f2 ff       	call   0x180612760
   1806ee381:	45 33 c0             	xor    r8d,r8d
   1806ee384:	48 8b d6             	mov    rdx,rsi
   1806ee387:	49 8b ce             	mov    rcx,r14
   1806ee38a:	e8 a1 bf f1 ff       	call   0x18060a330
   1806ee38f:	49 6b cc 38          	imul   rcx,r12,0x38
   1806ee393:	0f 31                	rdtsc
   1806ee395:	48 c1 e2 20          	shl    rdx,0x20
   1806ee399:	48 0b c2             	or     rax,rdx
   1806ee39c:	4a 2b 04 29          	sub    rax,QWORD PTR [rcx+r13*1]
   1806ee3a0:	4a 89 04 29          	mov    QWORD PTR [rcx+r13*1],rax
   1806ee3a4:	eb 41                	jmp    0x1806ee3e7
   1806ee3a6:	49 8b 46 10          	mov    rax,QWORD PTR [r14+0x10]
   1806ee3aa:	48 8d 3d f5 2b 2d 02 	lea    rdi,[rip+0x22d2bf5]        # 0x1829c0fa6
   1806ee3b1:	4c 8b c7             	mov    r8,rdi
   1806ee3b4:	48 8b 48 20          	mov    rcx,QWORD PTR [rax+0x20]
   1806ee3b8:	48 85 c9             	test   rcx,rcx
   1806ee3bb:	4c 0f 45 c1          	cmovne r8,rcx
   1806ee3bf:	48 85 d2             	test   rdx,rdx
   1806ee3c2:	74 0c                	je     0x1806ee3d0
   1806ee3c4:	48 8b 02             	mov    rax,QWORD PTR [rdx]
   1806ee3c7:	48 85 c0             	test   rax,rax
   1806ee3ca:	48 0f 45 f8          	cmovne rdi,rax
   1806ee3ce:	eb 07                	jmp    0x1806ee3d7
   1806ee3d0:	48 8d 3d 5d 67 41 02 	lea    rdi,[rip+0x241675d]        # 0x182b04b34
   1806ee3d7:	48 8b d7             	mov    rdx,rdi
   1806ee3da:	48 8d 0d 8f 20 43 02 	lea    rcx,[rip+0x243208f]        # 0x182b20470
   1806ee3e1:	ff 15 79 4f 2b 02    	call   QWORD PTR [rip+0x22b4f79]        # 0x1829a3360
   1806ee3e7:	48 8b 74 24 70       	mov    rsi,QWORD PTR [rsp+0x70]
   1806ee3ec:	48 83 c4 20          	add    rsp,0x20
   1806ee3f0:	41 5f                	pop    r15
   1806ee3f2:	41 5e                	pop    r14
   1806ee3f4:	41 5d                	pop    r13
   1806ee3f6:	41 5c                	pop    r12
   1806ee3f8:	5f                   	pop    rdi
   1806ee3f9:	5d                   	pop    rbp
   1806ee3fa:	5b                   	pop    rbx
   1806ee3fb:	c3                   	ret
