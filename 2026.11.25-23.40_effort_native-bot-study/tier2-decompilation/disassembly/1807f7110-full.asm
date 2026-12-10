
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f7110 <.text+0x7f6110>:
   1807f7110:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
   1807f7115:	4c 89 74 24 20       	mov    QWORD PTR [rsp+0x20],r14
   1807f711a:	55                   	push   rbp
   1807f711b:	48 8d 6c 24 a9       	lea    rbp,[rsp-0x57]
   1807f7120:	48 81 ec 90 00 00 00 	sub    rsp,0x90
   1807f7127:	4c 8b f1             	mov    r14,rcx
   1807f712a:	48 8b 89 68 18 00 00 	mov    rcx,QWORD PTR [rcx+0x1868]
   1807f7131:	e8 7a 31 bc ff       	call   0x1803ba2b0
   1807f7136:	0f 57 c9             	xorps  xmm1,xmm1
   1807f7139:	0f 2f c1             	comiss xmm0,xmm1
   1807f713c:	76 4a                	jbe    0x1807f7188
   1807f713e:	48 8d 05 7b cf 35 02 	lea    rax,[rip+0x235cf7b]        # 0x182b540c0
   1807f7145:	48 c7 45 0f 9d 09 00 	mov    QWORD PTR [rbp+0xf],0x99d
   1807f714c:	00 
   1807f714d:	48 89 45 07          	mov    QWORD PTR [rbp+0x7],rax
   1807f7151:	4c 8d 45 27          	lea    r8,[rbp+0x27]
   1807f7155:	0f 10 45 07          	movups xmm0,XMMWORD PTR [rbp+0x7]
   1807f7159:	48 8d 05 d8 d1 35 02 	lea    rax,[rip+0x235d1d8]        # 0x182b54338
   1807f7160:	ba 1e 00 00 00       	mov    edx,0x1e
   1807f7165:	48 89 45 17          	mov    QWORD PTR [rbp+0x17],rax
   1807f7169:	49 8b ce             	mov    rcx,r14
   1807f716c:	f2 0f 10 4d 17       	movsd  xmm1,QWORD PTR [rbp+0x17]
   1807f7171:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1807f7174:	0f 29 45 27          	movaps XMMWORD PTR [rbp+0x27],xmm0
   1807f7178:	f2 0f 11 4d 37       	movsd  QWORD PTR [rbp+0x37],xmm1
   1807f717d:	ff 90 68 0d 00 00    	call   QWORD PTR [rax+0xd68]
   1807f7183:	e9 16 02 00 00       	jmp    0x1807f739e
   1807f7188:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   1807f718f:	e8 7c 31 bc ff       	call   0x1803ba310
   1807f7194:	49 8b ce             	mov    rcx,r14
   1807f7197:	84 c0                	test   al,al
   1807f7199:	74 40                	je     0x1807f71db
   1807f719b:	48 8d 05 1e cf 35 02 	lea    rax,[rip+0x235cf1e]        # 0x182b540c0
   1807f71a2:	48 c7 45 0f a3 09 00 	mov    QWORD PTR [rbp+0xf],0x9a3
   1807f71a9:	00 
   1807f71aa:	48 89 45 07          	mov    QWORD PTR [rbp+0x7],rax
   1807f71ae:	4c 8d 45 27          	lea    r8,[rbp+0x27]
   1807f71b2:	0f 10 45 07          	movups xmm0,XMMWORD PTR [rbp+0x7]
   1807f71b6:	48 8d 05 7b d1 35 02 	lea    rax,[rip+0x235d17b]        # 0x182b54338
   1807f71bd:	33 d2                	xor    edx,edx
   1807f71bf:	48 89 45 17          	mov    QWORD PTR [rbp+0x17],rax
   1807f71c3:	f2 0f 10 4d 17       	movsd  xmm1,QWORD PTR [rbp+0x17]
   1807f71c8:	f2 0f 11 4d 37       	movsd  QWORD PTR [rbp+0x37],xmm1
   1807f71cd:	0f 29 45 27          	movaps XMMWORD PTR [rbp+0x27],xmm0
   1807f71d1:	e8 ba ec e1 ff       	call   0x180615e90
   1807f71d6:	e9 c3 01 00 00       	jmp    0x1807f739e
   1807f71db:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f71e2 <.text+0x7f61e2>:
   1807f71e2:	48 89 9c 24 a0 00 00 	mov    QWORD PTR [rsp+0xa0],rbx
   1807f71e9:	00 
   1807f71ea:	48 89 b4 24 a8 00 00 	mov    QWORD PTR [rsp+0xa8],rsi
   1807f71f1:	00 
   1807f71f2:	49 8b b6 68 18 00 00 	mov    rsi,QWORD PTR [r14+0x1868]
   1807f71f9:	8b b8 90 49 00 00    	mov    edi,DWORD PTR [rax+0x4990]
   1807f71ff:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
   1807f7203:	0f b6 98 48 03 00 00 	movzx  ebx,BYTE PTR [rax+0x348]
   1807f720a:	e8 81 59 62 00       	call   0x180e1cb90
   1807f720f:	44 8b cf             	mov    r9d,edi
   1807f7212:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   1807f7217:	44 8b c3             	mov    r8d,ebx
   1807f721a:	48 8d 0d bf 70 f3 02 	lea    rcx,[rip+0x2f370bf]        # 0x18372e2e0
   1807f7221:	48 8b d0             	mov    rdx,rax
   1807f7224:	e8 37 42 42 00       	call   0x180c1b460
   1807f7229:	48 8b f0             	mov    rsi,rax
   1807f722c:	48 85 c0             	test   rax,rax
   1807f722f:	75 12                	jne    0x1807f7243
   1807f7231:	48 c7 45 0f aa 09 00 	mov    QWORD PTR [rbp+0xf],0x9aa
   1807f7238:	00 
   1807f7239:	ba 01 00 00 00       	mov    edx,0x1
   1807f723e:	e9 13 01 00 00       	jmp    0x1807f7356
   1807f7243:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   1807f724a:	ba 59 00 00 00       	mov    edx,0x59
   1807f724f:	e8 9c 90 62 00       	call   0x180e202f0
   1807f7254:	84 c0                	test   al,al
   1807f7256:	0f 85 32 01 00 00    	jne    0x1807f738e
   1807f725c:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   1807f7263:	ba 09 00 00 00       	mov    edx,0x9
   1807f7268:	48 81 c1 e0 10 00 00 	add    rcx,0x10e0
   1807f726f:	e8 0c b3 d4 ff       	call   0x180542580
   1807f7274:	48 85 c0             	test   rax,rax
   1807f7277:	0f 84 cc 00 00 00    	je     0x1807f7349
   1807f727d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1807f7280:	48 8b c8             	mov    rcx,rax
   1807f7283:	ff 92 20 09 00 00    	call   QWORD PTR [rdx+0x920]
   1807f7289:	85 c0                	test   eax,eax
   1807f728b:	0f 85 b8 00 00 00    	jne    0x1807f7349
   1807f7291:	48 8b 05 08 b5 46 03 	mov    rax,QWORD PTR [rip+0x346b508]        # 0x183c627a0
   1807f7298:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1807f729c:	0f 84 94 00 00 00    	je     0x1807f7336
   1807f72a2:	48 8b ce             	mov    rcx,rsi

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f72a5 <.text+0x7f62a5>:
   1807f72a5:	0f 29 b4 24 80 00 00 	movaps XMMWORD PTR [rsp+0x80],xmm6
   1807f72ac:	00 
   1807f72ad:	e8 de 58 62 00       	call   0x180e1cb90
   1807f72b2:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   1807f72b5:	48 8d 55 07          	lea    rdx,[rbp+0x7]
   1807f72b9:	48 8b d8             	mov    rbx,rax
   1807f72bc:	4c 8b 81 c8 05 00 00 	mov    r8,QWORD PTR [rcx+0x5c8]
   1807f72c3:	49 8b ce             	mov    rcx,r14
   1807f72c6:	41 ff d0             	call   r8
   1807f72c9:	f3 0f 10 35 37 6e 2c 	movss  xmm6,DWORD PTR [rip+0x22c6e37]        # 0x182abe108
   1807f72d0:	02 
   1807f72d1:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f72d7:	f3 0f 11 74 24 38    	movss  DWORD PTR [rsp+0x38],xmm6
   1807f72dd:	33 ff                	xor    edi,edi
   1807f72df:	c6 44 24 30 01       	mov    BYTE PTR [rsp+0x30],0x1
   1807f72e4:	45 8b c1             	mov    r8d,r9d
   1807f72e7:	c7 44 24 28 64 00 00 	mov    DWORD PTR [rsp+0x28],0x64
   1807f72ee:	00 
   1807f72ef:	48 8b d3             	mov    rdx,rbx
   1807f72f2:	48 8b c8             	mov    rcx,rax
   1807f72f5:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
   1807f72f9:	e8 c2 58 5b 01       	call   0x181dacbc0
   1807f72fe:	48 8b ce             	mov    rcx,rsi
   1807f7301:	e8 8a 58 62 00       	call   0x180e1cb90
   1807f7306:	f3 0f 10 0d 02 2e 36 	movss  xmm1,DWORD PTR [rip+0x2362e02]        # 0x182b5a110
   1807f730d:	02 
   1807f730e:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f7314:	f3 0f 11 74 24 30    	movss  DWORD PTR [rsp+0x30],xmm6
   1807f731a:	45 8b c1             	mov    r8d,r9d
   1807f731d:	48 8b c8             	mov    rcx,rax
   1807f7320:	c6 44 24 28 01       	mov    BYTE PTR [rsp+0x28],0x1
   1807f7325:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
   1807f7329:	e8 82 3e 5c 01       	call   0x181dbb1b0
   1807f732e:	0f 28 b4 24 80 00 00 	movaps xmm6,XMMWORD PTR [rsp+0x80]
   1807f7335:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f7336 <.text+0x7f6336>:
   1807f7336:	48 b8 00 00 00 00 00 	movabs rax,0x100000000000000
   1807f733d:	00 00 01 
   1807f7340:	49 09 86 30 17 00 00 	or     QWORD PTR [r14+0x1730],rax
   1807f7347:	eb 45                	jmp    0x1807f738e
   1807f7349:	48 c7 45 0f b7 09 00 	mov    QWORD PTR [rbp+0xf],0x9b7
   1807f7350:	00 
   1807f7351:	ba 1e 00 00 00       	mov    edx,0x1e
   1807f7356:	48 8d 05 63 cd 35 02 	lea    rax,[rip+0x235cd63]        # 0x182b540c0
   1807f735d:	49 8b ce             	mov    rcx,r14
   1807f7360:	48 89 45 07          	mov    QWORD PTR [rbp+0x7],rax
   1807f7364:	4c 8d 45 27          	lea    r8,[rbp+0x27]
   1807f7368:	0f 10 45 07          	movups xmm0,XMMWORD PTR [rbp+0x7]
   1807f736c:	48 8d 05 c5 cf 35 02 	lea    rax,[rip+0x235cfc5]        # 0x182b54338
   1807f7373:	48 89 45 17          	mov    QWORD PTR [rbp+0x17],rax
   1807f7377:	f2 0f 10 4d 17       	movsd  xmm1,QWORD PTR [rbp+0x17]
   1807f737c:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1807f737f:	0f 29 45 27          	movaps XMMWORD PTR [rbp+0x27],xmm0
   1807f7383:	f2 0f 11 4d 37       	movsd  QWORD PTR [rbp+0x37],xmm1
   1807f7388:	ff 90 68 0d 00 00    	call   QWORD PTR [rax+0xd68]
   1807f738e:	48 8b 9c 24 a0 00 00 	mov    rbx,QWORD PTR [rsp+0xa0]
   1807f7395:	00 
   1807f7396:	48 8b b4 24 a8 00 00 	mov    rsi,QWORD PTR [rsp+0xa8]
   1807f739d:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f739e <.text+0x7f639e>:
   1807f739e:	4c 8d 9c 24 90 00 00 	lea    r11,[rsp+0x90]
   1807f73a5:	00 
   1807f73a6:	49 8b 7b 20          	mov    rdi,QWORD PTR [r11+0x20]
   1807f73aa:	4d 8b 73 28          	mov    r14,QWORD PTR [r11+0x28]
   1807f73ae:	49 8b e3             	mov    rsp,r11
   1807f73b1:	5d                   	pop    rbp
   1807f73b2:	c3                   	ret
