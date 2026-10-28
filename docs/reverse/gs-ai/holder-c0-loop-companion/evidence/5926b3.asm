
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005926b3:
  5926b3:	55                   	push   rbp
  5926b4:	48 89 e5             	mov    rbp,rsp
  5926b7:	53                   	push   rbx
  5926b8:	48 83 ec 18          	sub    rsp,0x18
  5926bc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5926c0:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5926c4:	e8 bc 0c 00 00       	call   593385
  5926c9:	48 89 c2             	mov    rdx,rax
  5926cc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5926d0:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  5926d4:	48 89 c1             	mov    rcx,rax
  5926d7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5926db:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  5926df:	48 89 cb             	mov    rbx,rcx
  5926e2:	48 29 c3             	sub    rbx,rax
  5926e5:	48 89 d8             	mov    rax,rbx
  5926e8:	48 c1 f8 03          	sar    rax,0x3
  5926ec:	48 83 e8 01          	sub    rax,0x1
  5926f0:	48 0f af d0          	imul   rdx,rax
  5926f4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5926f8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5926fb:	48 89 c1             	mov    rcx,rax
  5926fe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  592702:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  592706:	48 89 cb             	mov    rbx,rcx
  592709:	48 29 c3             	sub    rbx,rax
  59270c:	48 89 d8             	mov    rax,rbx
  59270f:	48 89 c1             	mov    rcx,rax
  592712:	48 c1 f9 02          	sar    rcx,0x2
  592716:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  59271d:	aa aa aa 
  592720:	48 0f af c1          	imul   rax,rcx
  592724:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  592728:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  59272c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  592730:	48 89 c2             	mov    rdx,rax
  592733:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  592737:	48 8b 00             	mov    rax,QWORD PTR [rax]
  59273a:	48 89 d3             	mov    rbx,rdx
  59273d:	48 29 c3             	sub    rbx,rax
  592740:	48 89 d8             	mov    rax,rbx
  592743:	48 89 c2             	mov    rdx,rax
  592746:	48 c1 fa 02          	sar    rdx,0x2
  59274a:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  592751:	aa aa aa 
  592754:	48 0f af c2          	imul   rax,rdx
  592758:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  59275c:	48 83 c4 18          	add    rsp,0x18
  592760:	5b                   	pop    rbx
  592761:	c9                   	leave
  592762:	c3                   	ret
