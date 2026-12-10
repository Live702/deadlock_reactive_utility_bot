
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d46120 <.text+0xd45120>:
   180d46120:	40 53                	rex push rbx
   180d46122:	57                   	push   rdi
   180d46123:	48 83 ec 38          	sub    rsp,0x38
   180d46127:	48 8b d9             	mov    rbx,rcx
   180d4612a:	e8 51 4b 8e ff       	call   0x18062ac80
   180d4612f:	48 8b 43 38          	mov    rax,QWORD PTR [rbx+0x38]
   180d46133:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180d46138:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   180d4613c:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d4613f:	e8 dc 81 cc ff       	call   0x180a0e320
   180d46144:	8b 7b 50             	mov    edi,DWORD PTR [rbx+0x50]
   180d46147:	83 ef 01             	sub    edi,0x1
   180d4614a:	0f 88 2b 01 00 00    	js     0x180d4627b

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d46150 <.text+0xd45150>:
   180d46150:	48 89 74 24 30       	mov    QWORD PTR [rsp+0x30],rsi
   180d46155:	4c 89 74 24 28       	mov    QWORD PTR [rsp+0x28],r14
   180d4615a:	4c 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],r15
   180d4615f:	4c 8b 3d ea 5d c8 02 	mov    r15,QWORD PTR [rip+0x2c85dea]        # 0x1839cbf50
   180d46166:	4c 63 f7             	movsxd r14,edi
   180d46169:	48 89 6c 24 68       	mov    QWORD PTR [rsp+0x68],rbp
   180d4616e:	4b 8d 34 76          	lea    rsi,[r14+r14*2]
   180d46172:	48 c1 e6 03          	shl    rsi,0x3
   180d46176:	66 66 0f 1f 84 00 00 	data16 nop WORD PTR [rax+rax*1+0x0]
   180d4617d:	00 00 00 
   180d46180:	4c 8b 4b 58          	mov    r9,QWORD PTR [rbx+0x58]
   180d46184:	42 8b 4c 0e 08       	mov    ecx,DWORD PTR [rsi+r9*1+0x8]
   180d46189:	83 f9 ff             	cmp    ecx,0xffffffff
   180d4618c:	74 61                	je     0x180d461ef
   180d4618e:	4d 85 ff             	test   r15,r15
   180d46191:	74 5c                	je     0x180d461ef
   180d46193:	83 f9 fe             	cmp    ecx,0xfffffffe
   180d46196:	74 57                	je     0x180d461ef
   180d46198:	8b c1                	mov    eax,ecx
   180d4619a:	25 ff 7f 00 00       	and    eax,0x7fff
   180d4619f:	8b d0                	mov    edx,eax
   180d461a1:	48 c1 e8 09          	shr    rax,0x9
   180d461a5:	4d 8b 04 c7          	mov    r8,QWORD PTR [r15+rax*8]
   180d461a9:	4d 85 c0             	test   r8,r8
   180d461ac:	74 41                	je     0x180d461ef
   180d461ae:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180d461b4:	48 6b c2 70          	imul   rax,rdx,0x70
   180d461b8:	49 03 c0             	add    rax,r8
   180d461bb:	74 32                	je     0x180d461ef
   180d461bd:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180d461c0:	75 2d                	jne    0x180d461ef
   180d461c2:	f3 0f 10 53 7c       	movss  xmm2,DWORD PTR [rbx+0x7c]
   180d461c7:	49 8d 51 10          	lea    rdx,[r9+0x10]
   180d461cb:	48 03 d6             	add    rdx,rsi
   180d461ce:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   180d461d3:	e8 a8 be 50 ff       	call   0x180252080
   180d461d8:	4c 8b c0             	mov    r8,rax
   180d461db:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   180d461e0:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180d461e5:	e8 d6 d7 50 ff       	call   0x1802539c0
   180d461ea:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   180d461ed:	74 68                	je     0x180d46257
   180d461ef:	49 8b c6             	mov    rax,r14
   180d461f2:	48 63 ef             	movsxd rbp,edi
   180d461f5:	33 d2                	xor    edx,edx
   180d461f7:	ff cf                	dec    edi
   180d461f9:	49 ff ce             	dec    r14
   180d461fc:	48 83 ee 18          	sub    rsi,0x18
   180d46200:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180d46204:	48 8b 43 58          	mov    rax,QWORD PTR [rbx+0x58]
   180d46208:	48 8d 0c c8          	lea    rcx,[rax+rcx*8]
   180d4620c:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d4620f:	ff 50 20             	call   QWORD PTR [rax+0x20]
   180d46212:	8b 43 50             	mov    eax,DWORD PTR [rbx+0x50]
   180d46215:	2b c5                	sub    eax,ebp
   180d46217:	ff c8                	dec    eax
   180d46219:	85 c0                	test   eax,eax
   180d4621b:	7e 30                	jle    0x180d4624d
   180d4621d:	4c 8b 4b 58          	mov    r9,QWORD PTR [rbx+0x58]
   180d46221:	48 98                	cdqe
   180d46223:	4c 8d 04 40          	lea    r8,[rax+rax*2]
   180d46227:	8d 45 01             	lea    eax,[rbp+0x1]
   180d4622a:	49 c1 e0 03          	shl    r8,0x3
   180d4622e:	48 63 c8             	movsxd rcx,eax
   180d46231:	48 8d 04 49          	lea    rax,[rcx+rcx*2]
   180d46235:	48 8d 0c 6d 00 00 00 	lea    rcx,[rbp*2+0x0]
   180d4623c:	00 
   180d4623d:	48 03 cd             	add    rcx,rbp
   180d46240:	49 8d 14 c1          	lea    rdx,[r9+rax*8]
   180d46244:	49 8d 0c c9          	lea    rcx,[r9+rcx*8]
   180d46248:	e8 b3 4e bd 01       	call   0x18291b100
   180d4624d:	ff 4b 50             	dec    DWORD PTR [rbx+0x50]
   180d46250:	4c 8b 3d f9 5c c8 02 	mov    r15,QWORD PTR [rip+0x2c85cf9]        # 0x1839cbf50
   180d46257:	49 ff ce             	dec    r14
   180d4625a:	48 83 ee 18          	sub    rsi,0x18
   180d4625e:	83 ef 01             	sub    edi,0x1
   180d46261:	0f 89 19 ff ff ff    	jns    0x180d46180
   180d46267:	4c 8b 7c 24 20       	mov    r15,QWORD PTR [rsp+0x20]
   180d4626c:	4c 8b 74 24 28       	mov    r14,QWORD PTR [rsp+0x28]
   180d46271:	48 8b 74 24 30       	mov    rsi,QWORD PTR [rsp+0x30]
   180d46276:	48 8b 6c 24 68       	mov    rbp,QWORD PTR [rsp+0x68]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d4627b <.text+0xd4527b>:
   180d4627b:	48 83 c4 38          	add    rsp,0x38
   180d4627f:	5f                   	pop    rdi
   180d46280:	5b                   	pop    rbx
   180d46281:	c3                   	ret
