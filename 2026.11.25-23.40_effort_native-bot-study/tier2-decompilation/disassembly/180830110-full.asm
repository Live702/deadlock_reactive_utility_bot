
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830110 <.text+0x82f110>:
   180830110:	40 57                	rex push rdi
   180830112:	41 56                	push   r14
   180830114:	48 83 ec 68          	sub    rsp,0x68
   180830118:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   18083011c:	48 8b f9             	mov    rdi,rcx
   18083011f:	48 8d 8c 24 88 00 00 	lea    rcx,[rsp+0x88]
   180830126:	00 
   180830127:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18083012a:	e8 f1 e1 1d 00       	call   0x180a0e320
   18083012f:	4c 8d 84 24 88 00 00 	lea    r8,[rsp+0x88]
   180830136:	00 
   180830137:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   18083013e:	00 
   18083013f:	48 8d 8f 94 18 00 00 	lea    rcx,[rdi+0x1894]
   180830146:	e8 75 38 a2 ff       	call   0x1802539c0
   18083014b:	80 38 00             	cmp    BYTE PTR [rax],0x0
   18083014e:	7e 1b                	jle    0x18083016b
   180830150:	48 b8 00 00 00 00 01 	movabs rax,0x100000000
   180830157:	00 00 00 
   18083015a:	48 09 87 30 17 00 00 	or     QWORD PTR [rdi+0x1730],rax
   180830161:	b0 01                	mov    al,0x1
   180830163:	48 83 c4 68          	add    rsp,0x68
   180830167:	41 5e                	pop    r14
   180830169:	5f                   	pop    rdi
   18083016a:	c3                   	ret
   18083016b:	48 8b 05 fe 26 43 03 	mov    rax,QWORD PTR [rip+0x34326fe]        # 0x183c62870
   180830172:	48 89 9c 24 90 00 00 	mov    QWORD PTR [rsp+0x90],rbx
   180830179:	00 
   18083017a:	48 89 ac 24 98 00 00 	mov    QWORD PTR [rsp+0x98],rbp
   180830181:	00 
   180830182:	48 89 74 24 60       	mov    QWORD PTR [rsp+0x60],rsi
   180830187:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18083018b:	0f 29 74 24 50       	movaps XMMWORD PTR [rsp+0x50],xmm6
   180830190:	0f 29 7c 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm7
   180830195:	0f 85 66 02 00 00    	jne    0x180830401
   18083019b:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   1808301a2:	00 
   1808301a3:	48 8b cf             	mov    rcx,rdi
   1808301a6:	e8 d5 c3 ca 01       	call   0x1824dc580
   1808301ab:	48 8b 05 4e 3c ff 02 	mov    rax,QWORD PTR [rip+0x2ff3c4e]        # 0x183823e00
   1808301b2:	48 8b 0d 67 26 43 03 	mov    rcx,QWORD PTR [rip+0x3432667]        # 0x183c62820
   1808301b9:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
   1808301bc:	03 84 24 80 00 00 00 	add    eax,DWORD PTR [rsp+0x80]
   1808301c3:	99                   	cdq
   1808301c4:	f7 79 58             	idiv   DWORD PTR [rcx+0x58]
   1808301c7:	85 d2                	test   edx,edx
   1808301c9:	0f 85 32 02 00 00    	jne    0x180830401
   1808301cf:	48 8b 8f 70 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1870]
   1808301d6:	e8 95 e5 fa ff       	call   0x1807de770
   1808301db:	84 c0                	test   al,al
   1808301dd:	0f 85 1e 02 00 00    	jne    0x180830401
   1808301e3:	48 8b cf             	mov    rcx,rdi
   1808301e6:	e8 e5 a4 fe ff       	call   0x18081a6d0
   1808301eb:	84 c0                	test   al,al
   1808301ed:	0f 85 0e 02 00 00    	jne    0x180830401
   1808301f3:	48 8b cf             	mov    rcx,rdi
   1808301f6:	e8 d5 fb db ff       	call   0x1805efdd0
   1808301fb:	48 8b c8             	mov    rcx,rax
   1808301fe:	e8 9d aa 41 00       	call   0x180c4aca0
   180830203:	84 c0                	test   al,al
   180830205:	0f 85 f6 01 00 00    	jne    0x180830401
   18083020b:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180830212:	e8 e9 8e 41 00       	call   0x180c49100
   180830217:	48 8b f0             	mov    rsi,rax
   18083021a:	48 85 c0             	test   rax,rax
   18083021d:	0f 84 de 01 00 00    	je     0x180830401
   180830223:	48 8d af 6c 17 00 00 	lea    rbp,[rdi+0x176c]
   18083022a:	48 8b cd             	mov    rcx,rbp
   18083022d:	e8 6e b5 b7 ff       	call   0x1803ab7a0
   180830232:	84 c0                	test   al,al
   180830234:	0f 84 c7 01 00 00    	je     0x180830401
   18083023a:	48 8b cd             	mov    rcx,rbp
   18083023d:	e8 be b5 b7 ff       	call   0x1803ab800
   180830242:	48 8b c8             	mov    rcx,rax
   180830245:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180830248:	ff 92 30 05 00 00    	call   QWORD PTR [rdx+0x530]
   18083024e:	84 c0                	test   al,al
   180830250:	0f 84 ab 01 00 00    	je     0x180830401
   180830256:	48 8b cd             	mov    rcx,rbp
   180830259:	e8 d2 1c a2 ff       	call   0x180251f30
   18083025e:	48 8b 0f             	mov    rcx,QWORD PTR [rdi]
   180830261:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   180830266:	48 8b d8             	mov    rbx,rax
   180830269:	4c 8b 81 c8 05 00 00 	mov    r8,QWORD PTR [rcx+0x5c8]
   180830270:	48 8b cf             	mov    rcx,rdi
   180830273:	41 ff d0             	call   r8
   180830276:	45 33 c0             	xor    r8d,r8d
   180830279:	48 8b d3             	mov    rdx,rbx
   18083027c:	48 8b c8             	mov    rcx,rax
   18083027f:	e8 9c 9b 40 00       	call   0x180c39e20
   180830284:	84 c0                	test   al,al
   180830286:	0f 84 75 01 00 00    	je     0x180830401
   18083028c:	48 8b cd             	mov    rcx,rbp
   18083028f:	e8 9c 1c a2 ff       	call   0x180251f30
   180830294:	33 c9                	xor    ecx,ecx
   180830296:	45 33 c9             	xor    r9d,r9d
   180830299:	48 89 4c 24 28       	mov    QWORD PTR [rsp+0x28],rcx
   18083029e:	4c 8b c0             	mov    r8,rax
   1808302a1:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   1808302a6:	33 d2                	xor    edx,edx
   1808302a8:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   1808302af:	e8 7c 4f 5e 00       	call   0x180e15230
   1808302b4:	48 8b cd             	mov    rcx,rbp
   1808302b7:	0f 28 f8             	movaps xmm7,xmm0
   1808302ba:	e8 41 b5 b7 ff       	call   0x1803ab800
   1808302bf:	48 8b c8             	mov    rcx,rax
   1808302c2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1808302c5:	ff 92 08 02 00 00    	call   QWORD PTR [rdx+0x208]
   1808302cb:	83 f8 04             	cmp    eax,0x4
   1808302ce:	75 6a                	jne    0x18083033a
   1808302d0:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1808302d3:	48 8b ce             	mov    rcx,rsi
   1808302d6:	ff 90 e8 0b 00 00    	call   QWORD PTR [rax+0xbe8]
   1808302dc:	f3 0f 59 05 6c 70 1a 	mulss  xmm0,DWORD PTR [rip+0x21a706c]        # 0x1829d7350
   1808302e3:	02 
   1808302e4:	0f 2f c7             	comiss xmm0,xmm7
   1808302e7:	72 51                	jb     0x18083033a
   1808302e9:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1808302ec:	48 8b cd             	mov    rcx,rbp
   1808302ef:	48 8b 98 a8 0b 00 00 	mov    rbx,QWORD PTR [rax+0xba8]
   1808302f6:	e8 35 1c a2 ff       	call   0x180251f30
   1808302fb:	48 8b d0             	mov    rdx,rax
   1808302fe:	48 8b ce             	mov    rcx,rsi
   180830301:	ff d3                	call   rbx
   180830303:	48 8b cd             	mov    rcx,rbp
   180830306:	0f 28 f0             	movaps xmm6,xmm0
   180830309:	e8 f2 b4 b7 ff       	call   0x1803ab800
   18083030e:	48 8b c8             	mov    rcx,rax
   180830311:	e8 ba 41 52 01       	call   0x181d544d0
   180830316:	66 0f 6e c8          	movd   xmm1,eax
   18083031a:	0f 5b c9             	cvtdq2ps xmm1,xmm1
   18083031d:	0f 2f f1             	comiss xmm6,xmm1
   180830320:	76 18                	jbe    0x18083033a
   180830322:	48 b8 00 00 00 00 01 	movabs rax,0x100000000
   180830329:	00 00 00 
   18083032c:	48 09 87 38 17 00 00 	or     QWORD PTR [rdi+0x1738],rax
   180830333:	b0 01                	mov    al,0x1
   180830335:	e9 c9 00 00 00       	jmp    0x180830403
   18083033a:	48 8d 0d e7 24 43 03 	lea    rcx,[rip+0x34324e7]        # 0x183c62828
   180830341:	e8 5a ef ba ff       	call   0x1803df2a0
   180830346:	0f 2f f8             	comiss xmm7,xmm0
   180830349:	0f 87 b2 00 00 00    	ja     0x180830401
   18083034f:	48 8b 87 70 18 00 00 	mov    rax,QWORD PTR [rdi+0x1870]
   180830356:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   18083035d:	f3 0f 10 71 70       	movss  xmm6,DWORD PTR [rcx+0x70]
   180830362:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180830369:	e8 e2 e4 a3 ff       	call   0x18026e850
   18083036e:	48 85 c0             	test   rax,rax
   180830371:	74 1c                	je     0x18083038f
   180830373:	80 b8 24 16 00 00 00 	cmp    BYTE PTR [rax+0x1624],0x0
   18083037a:	74 13                	je     0x18083038f
   18083037c:	48 8b 87 70 18 00 00 	mov    rax,QWORD PTR [rdi+0x1870]
   180830383:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   18083038a:	f3 0f 10 71 74       	movss  xmm6,DWORD PTR [rcx+0x74]
   18083038f:	f3 0f 10 0d bd 6f 1a 	movss  xmm1,DWORD PTR [rip+0x21a6fbd]        # 0x1829d7354
   180830396:	02 
   180830397:	0f 57 c0             	xorps  xmm0,xmm0
   18083039a:	ff 15 90 2e 17 02    	call   QWORD PTR [rip+0x2172e90]        # 0x1829a3230
   1808303a0:	0f 2f f0             	comiss xmm6,xmm0
   1808303a3:	72 5c                	jb     0x180830401
   1808303a5:	48 8d 0d 8c 24 43 03 	lea    rcx,[rip+0x343248c]        # 0x183c62838
   1808303ac:	e8 5f b5 a3 ff       	call   0x18026b910
   1808303b1:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   1808303b5:	48 8d 8c 24 80 00 00 	lea    rcx,[rsp+0x80]
   1808303bc:	00 
   1808303bd:	0f 28 f0             	movaps xmm6,xmm0
   1808303c0:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1808303c3:	e8 58 df 1d 00       	call   0x180a0e320
   1808303c8:	0f 28 d6             	movaps xmm2,xmm6
   1808303cb:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   1808303d2:	00 
   1808303d3:	48 8d 8c 24 88 00 00 	lea    rcx,[rsp+0x88]
   1808303da:	00 
   1808303db:	e8 a0 1c a2 ff       	call   0x180252080
   1808303e0:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   1808303e4:	48 b8 00 00 00 00 01 	movabs rax,0x100000000
   1808303eb:	00 00 00 
   1808303ee:	f3 0f 11 87 94 18 00 	movss  DWORD PTR [rdi+0x1894],xmm0
   1808303f5:	00 
   1808303f6:	48 09 87 30 17 00 00 	or     QWORD PTR [rdi+0x1730],rax
   1808303fd:	b0 01                	mov    al,0x1
   1808303ff:	eb 02                	jmp    0x180830403
   180830401:	32 c0                	xor    al,al
   180830403:	0f 28 74 24 50       	movaps xmm6,XMMWORD PTR [rsp+0x50]
   180830408:	48 8b 74 24 60       	mov    rsi,QWORD PTR [rsp+0x60]
   18083040d:	48 8b ac 24 98 00 00 	mov    rbp,QWORD PTR [rsp+0x98]
   180830414:	00 
   180830415:	48 8b 9c 24 90 00 00 	mov    rbx,QWORD PTR [rsp+0x90]
   18083041c:	00 
   18083041d:	0f 28 7c 24 40       	movaps xmm7,XMMWORD PTR [rsp+0x40]
   180830422:	48 83 c4 68          	add    rsp,0x68
   180830426:	41 5e                	pop    r14
   180830428:	5f                   	pop    rdi
   180830429:	c3                   	ret
