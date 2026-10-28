
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005930f0:
  5930f0:	55                   	push   rbp
  5930f1:	48 89 e5             	mov    rbp,rsp
  5930f4:	53                   	push   rbx
  5930f5:	48 83 ec 18          	sub    rsp,0x18
  5930f9:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5930fd:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  593101:	e8 05 0a 00 00       	call   593b0b
  593106:	48 89 c2             	mov    rdx,rax
  593109:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59310d:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  593111:	48 89 c1             	mov    rcx,rax
  593114:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  593118:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  59311c:	48 89 cb             	mov    rbx,rcx
  59311f:	48 29 c3             	sub    rbx,rax
  593122:	48 89 d8             	mov    rax,rbx
  593125:	48 c1 f8 03          	sar    rax,0x3
  593129:	48 83 e8 01          	sub    rax,0x1
  59312d:	48 0f af d0          	imul   rdx,rax
  593131:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  593135:	48 8b 00             	mov    rax,QWORD PTR [rax]
  593138:	48 89 c1             	mov    rcx,rax
  59313b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59313f:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  593143:	48 89 cb             	mov    rbx,rcx
  593146:	48 29 c3             	sub    rbx,rax
  593149:	48 89 d8             	mov    rax,rbx
  59314c:	48 89 c1             	mov    rcx,rax
  59314f:	48 c1 f9 02          	sar    rcx,0x2
  593153:	48 b8 cd cc cc cc cc 	movabs rax,0xcccccccccccccccd
  59315a:	cc cc cc 
  59315d:	48 0f af c1          	imul   rax,rcx
  593161:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  593165:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  593169:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  59316d:	48 89 c2             	mov    rdx,rax
  593170:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  593174:	48 8b 00             	mov    rax,QWORD PTR [rax]
  593177:	48 89 d3             	mov    rbx,rdx
  59317a:	48 29 c3             	sub    rbx,rax
  59317d:	48 89 d8             	mov    rax,rbx
  593180:	48 89 c2             	mov    rdx,rax
  593183:	48 c1 fa 02          	sar    rdx,0x2
  593187:	48 b8 cd cc cc cc cc 	movabs rax,0xcccccccccccccccd
  59318e:	cc cc cc 
  593191:	48 0f af c2          	imul   rax,rdx
  593195:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  593199:	48 83 c4 18          	add    rsp,0x18
  59319d:	5b                   	pop    rbx
  59319e:	c9                   	leave
  59319f:	c3                   	ret
