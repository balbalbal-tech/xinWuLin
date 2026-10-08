
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000640600 <_ZN11KResListSvrD1Ev@@Base+0x16450>:
  640600:	55                   	push   rbp
  640601:	48 89 e5             	mov    rbp,rsp
  640604:	53                   	push   rbx
  640605:	48 83 ec 48          	sub    rsp,0x48
  640609:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  64060d:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  640611:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  640615:	48 89 4d c0          	mov    QWORD PTR [rbp-0x40],rcx
  640619:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64061d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  640620:	48 83 c0 10          	add    rax,0x10
  640624:	48 8b 00             	mov    rax,QWORD PTR [rax]
  640627:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  64062b:	48 89 d7             	mov    rdi,rdx
  64062e:	ff d0                	call   rax
  640630:	85 c0                	test   eax,eax
  640632:	0f 95 c0             	setne  al
  640635:	84 c0                	test   al,al
  640637:	0f 84 95 00 00 00    	je     6406d2 <_ZN11KResListSvrD1Ev@@Base+0x16522>
  64063d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  640641:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  640645:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  640649:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  64064c:	85 c0                	test   eax,eax
  64064e:	78 6e                	js     6406be <_ZN11KResListSvrD1Ev@@Base+0x1650e>
  640650:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  640654:	44 8b 80 90 00 00 00 	mov    r8d,DWORD PTR [rax+0x90]
  64065b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64065f:	8b b0 8c 00 00 00    	mov    esi,DWORD PTR [rax+0x8c]
  640665:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  640669:	8b 88 84 00 00 00    	mov    ecx,DWORD PTR [rax+0x84]
  64066f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  640673:	8b 90 80 00 00 00    	mov    edx,DWORD PTR [rax+0x80]
  640679:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64067d:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  640680:	48 8b 1d e1 d8 84 01 	mov    rbx,QWORD PTR [rip+0x184d8e1]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640687:	48 8b 3b             	mov    rdi,QWORD PTR [rbx]
  64068a:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  64068e:	8b 5b 74             	mov    ebx,DWORD PTR [rbx+0x74]
  640691:	48 63 db             	movsxd rbx,ebx
  640694:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  64069b:	48 01 df             	add    rdi,rbx
  64069e:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  6406a2:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  6406a7:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  6406ab:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  6406af:	45 89 c1             	mov    r9d,r8d
  6406b2:	41 89 f0             	mov    r8d,esi
  6406b5:	89 c6                	mov    esi,eax
  6406b7:	e8 14 93 09 00       	call   6d99d0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf6c6>
  6406bc:	eb 14                	jmp    6406d2 <_ZN11KResListSvrD1Ev@@Base+0x16522>
  6406be:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6406c2:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  6406c8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6406cc:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  6406d2:	48 83 c4 48          	add    rsp,0x48
  6406d6:	5b                   	pop    rbx
  6406d7:	c9                   	leave
  6406d8:	c3                   	ret
