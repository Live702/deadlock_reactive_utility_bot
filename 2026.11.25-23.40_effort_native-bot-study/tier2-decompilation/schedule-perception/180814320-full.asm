
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180814320 <.text+0x813320>:
   180814320:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180814325:	57                   	push   rdi
   180814326:	48 83 ec 30          	sub    rsp,0x30
   18081432a:	48 89 91 70 18 00 00 	mov    QWORD PTR [rcx+0x1870],rdx
   180814331:	45 33 c0             	xor    r8d,r8d
   180814334:	48 8b 42 18          	mov    rax,QWORD PTR [rdx+0x18]
   180814338:	48 8b d9             	mov    rbx,rcx
   18081433b:	33 d2                	xor    edx,edx
   18081433d:	48 89 81 68 18 00 00 	mov    QWORD PTR [rcx+0x1868],rax
   180814344:	e8 17 d8 61 00       	call   0x180e31b60
   180814349:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18081434c:	48 8b cb             	mov    rcx,rbx
   18081434f:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180814355:	48 85 c0             	test   rax,rax
   180814358:	74 14                	je     0x18081436e
   18081435a:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18081435d:	48 8b cb             	mov    rcx,rbx
   180814360:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   180814366:	48 8b c8             	mov    rcx,rax
   180814369:	e8 32 7e 58 01       	call   0x181d9c1a0
   18081436e:	48 8b 93 68 18 00 00 	mov    rdx,QWORD PTR [rbx+0x1868]
   180814375:	41 b0 01             	mov    r8b,0x1
   180814378:	48 8b cb             	mov    rcx,rbx
   18081437b:	e8 a0 83 60 00       	call   0x180e1c720
   180814380:	48 8b 83 20 03 00 00 	mov    rax,QWORD PTR [rbx+0x320]
   180814387:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   18081438c:	48 8b cb             	mov    rcx,rbx
   18081438f:	f3 0f 10 88 74 0c 00 	movss  xmm1,DWORD PTR [rax+0xc74]
   180814396:	00 
   180814397:	f3 0f 11 4c 24 28    	movss  DWORD PTR [rsp+0x28],xmm1
   18081439d:	48 c7 44 24 20 00 00 	mov    QWORD PTR [rsp+0x20],0x0
   1808143a4:	00 00 
   1808143a6:	e8 25 ce 61 00       	call   0x180e311d0
   1808143ab:	48 8b cb             	mov    rcx,rbx
   1808143ae:	e8 0d 54 53 00       	call   0x180d497c0
   1808143b3:	48 8b cb             	mov    rcx,rbx
   1808143b6:	e8 65 13 fd ff       	call   0x1807e5720
   1808143bb:	48 8b bb f8 0e 00 00 	mov    rdi,QWORD PTR [rbx+0xef8]
   1808143c2:	33 d2                	xor    edx,edx
   1808143c4:	48 8b cf             	mov    rcx,rdi
   1808143c7:	c7 83 10 17 00 00 00 	mov    DWORD PTR [rbx+0x1710],0xbf800000
   1808143ce:	00 80 bf 
   1808143d1:	e8 da 6e e3 ff       	call   0x18064b2b0
   1808143d6:	85 c0                	test   eax,eax
   1808143d8:	79 04                	jns    0x1808143de
   1808143da:	33 c9                	xor    ecx,ecx
   1808143dc:	eb 0f                	jmp    0x1808143ed
   1808143de:	48 63 c8             	movsxd rcx,eax
   1808143e1:	48 8b 47 70          	mov    rax,QWORD PTR [rdi+0x70]
   1808143e5:	48 c1 e1 05          	shl    rcx,0x5
   1808143e9:	48 8b 0c 01          	mov    rcx,QWORD PTR [rcx+rax*1]
   1808143ed:	48 8b 93 20 03 00 00 	mov    rdx,QWORD PTR [rbx+0x320]
   1808143f4:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   1808143f9:	48 83 c4 30          	add    rsp,0x30
   1808143fd:	5f                   	pop    rdi
   1808143fe:	e9 fd fe ff ff       	jmp    0x180814300
