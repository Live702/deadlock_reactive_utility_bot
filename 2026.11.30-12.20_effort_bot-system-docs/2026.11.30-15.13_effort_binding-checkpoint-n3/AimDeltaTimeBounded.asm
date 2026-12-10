
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180650670 <.text+0x64f670>:
   180650670:	48 8b 49 10          	mov    rcx,QWORD PTR [rcx+0x10]
   180650674:	8b 49 38             	mov    ecx,DWORD PTR [rcx+0x38]
   180650677:	e9 94 d7 3c 00       	jmp    0x180a1de10
   18065067c:	cc                   	int3
   18065067d:	cc                   	int3
   18065067e:	cc                   	int3
   18065067f:	cc                   	int3
   180650680:	48 8b 41 08          	mov    rax,QWORD PTR [rcx+0x8]
   180650684:	48 8b 88 98 00 00 00 	mov    rcx,QWORD PTR [rax+0x98]
   18065068b:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18065068e:	48 ff 60 68          	rex.W jmp QWORD PTR [rax+0x68]
   180650692:	cc                   	int3
   180650693:	cc                   	int3
   180650694:	cc                   	int3
   180650695:	cc                   	int3
   180650696:	cc                   	int3
   180650697:	cc                   	int3
   180650698:	cc                   	int3
   180650699:	cc                   	int3
   18065069a:	cc                   	int3
   18065069b:	cc                   	int3
   18065069c:	cc                   	int3
   18065069d:	cc                   	int3
   18065069e:	cc                   	int3
   18065069f:	cc                   	int3
   1806506a0:	48 8b 41 08          	mov    rax,QWORD PTR [rcx+0x8]
   1806506a4:	48 8b 88 98 00 00 00 	mov    rcx,QWORD PTR [rax+0x98]
   1806506ab:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806506ae:	48 ff 60 78          	rex.W jmp QWORD PTR [rax+0x78]
   1806506b2:	cc                   	int3
   1806506b3:	cc                   	int3
   1806506b4:	cc                   	int3
   1806506b5:	cc                   	int3
   1806506b6:	cc                   	int3
   1806506b7:	cc                   	int3
   1806506b8:	cc                   	int3
   1806506b9:	cc                   	int3
   1806506ba:	cc                   	int3
   1806506bb:	cc                   	int3
   1806506bc:	cc                   	int3
   1806506bd:	cc                   	int3
   1806506be:	cc                   	int3
   1806506bf:	cc                   	int3
   1806506c0:	40 53                	rex push rbx
   1806506c2:	48 83 ec 20          	sub    rsp,0x20
   1806506c6:	48 8b da             	mov    rbx,rdx
   1806506c9:	45 85 c0             	test   r8d,r8d
   1806506cc:	0f 84 9e 00 00 00    	je     0x180650770
   1806506d2:	41 83 e8 01          	sub    r8d,0x1
   1806506d6:	74 57                	je     0x18065072f
   1806506d8:	41 83 f8 01          	cmp    r8d,0x1
   1806506dc:	74 10                	je     0x1806506ee
   1806506de:	48                   	rex.W
   1806506df:	c7                   	.byte 0xc7
