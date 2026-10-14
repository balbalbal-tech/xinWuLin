
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005b0410:
  5b0410:	48 8b 05 51 db 8d 01 	mov    rax,QWORD PTR [rip+0x18ddb51]        # 1e8df68
  5b0417:	48 89 c7             	mov    rdi,rax
  5b041a:	e8 6b 46 f2 ff       	call   4d4a8a
  5b041f:	89 c1                	mov    ecx,eax
  5b0421:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  5b0426:	89 c8                	mov    eax,ecx
  5b0428:	f7 ea                	imul   edx
  5b042a:	d1 fa                	sar    edx,1
  5b042c:	89 c8                	mov    eax,ecx
  5b042e:	c1 f8 1f             	sar    eax,0x1f
  5b0431:	29 c2                	sub    edx,eax
  5b0433:	89 d0                	mov    eax,edx
  5b0435:	c1 e0 03             	shl    eax,0x3
  5b0438:	01 d0                	add    eax,edx
  5b043a:	89 ca                	mov    edx,ecx
  5b043c:	29 c2                	sub    edx,eax
  5b043e:	85 d2                	test   edx,edx
  5b0440:	0f 94 c0             	sete   al
  5b0443:	84 c0                	test   al,al
  5b0445:	0f 84 aa 19 00 00    	je     5b1df5
