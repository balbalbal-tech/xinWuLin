
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>:
  5ffc8a:	55                   	push   rbp
  5ffc8b:	48 89 e5             	mov    rbp,rsp
  5ffc8e:	53                   	push   rbx
  5ffc8f:	48 83 ec 38          	sub    rsp,0x38
  5ffc93:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5ffc97:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5ffc9b:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  5ffc9f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffca3:	44 8b 80 90 00 00 00 	mov    r8d,DWORD PTR [rax+0x90]
  5ffcaa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffcae:	8b b0 8c 00 00 00    	mov    esi,DWORD PTR [rax+0x8c]
  5ffcb4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffcb8:	8b 88 84 00 00 00    	mov    ecx,DWORD PTR [rax+0x84]
  5ffcbe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffcc2:	8b 90 80 00 00 00    	mov    edx,DWORD PTR [rax+0x80]
  5ffcc8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffccc:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5ffccf:	48 8b 1d 92 e2 88 01 	mov    rbx,QWORD PTR [rip+0x188e292]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5ffcd6:	48 8b 3b             	mov    rdi,QWORD PTR [rbx]
  5ffcd9:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  5ffcdd:	8b 5b 74             	mov    ebx,DWORD PTR [rbx+0x74]
  5ffce0:	48 63 db             	movsxd rbx,ebx
  5ffce3:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  5ffcea:	48 01 df             	add    rdi,rbx
  5ffced:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  5ffcf1:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  5ffcf6:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  5ffcfa:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  5ffcfe:	45 89 c1             	mov    r9d,r8d
  5ffd01:	41 89 f0             	mov    r8d,esi
  5ffd04:	89 c6                	mov    esi,eax
  5ffd06:	e8 c5 9c 0d 00       	call   6d99d0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf6c6>
  5ffd0b:	48 83 c4 38          	add    rsp,0x38
  5ffd0f:	5b                   	pop    rbx
  5ffd10:	c9                   	leave
  5ffd11:	c3                   	ret
