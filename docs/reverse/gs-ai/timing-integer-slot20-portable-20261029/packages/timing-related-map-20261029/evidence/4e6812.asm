
verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004e6812 <_ZN12KNpcTemplateD1Ev@@Base+0xe068>:
  4e6812:	55                   	push   rbp
  4e6813:	48 89 e5             	mov    rbp,rsp
  4e6816:	48 83 ec 60          	sub    rsp,0x60
  4e681a:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  4e681e:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  4e6821:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4e6825:	48 89 c7             	mov    rdi,rax
  4e6828:	e8 17 c5 00 00       	call   4f2d44 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9ec2>
  4e682d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4e6831:	48 8d 90 60 72 08 00 	lea    rdx,[rax+0x87260]
  4e6838:	48 8d 45 b4          	lea    rax,[rbp-0x4c]
  4e683c:	48 89 c6             	mov    rsi,rax
  4e683f:	48 89 d7             	mov    rdi,rdx
  4e6842:	e8 ed e6 00 00       	call   4f4f34 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1b8e>
  4e6847:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4e684b:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4e684f:	ba 10 00 00 00       	mov    edx,0x10
  4e6854:	be 00 00 00 00       	mov    esi,0x0
  4e6859:	48 89 c7             	mov    rdi,rax
  4e685c:	e8 07 4a f6 ff       	call   44b268 <memset@plt>
  4e6861:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4e6865:	48 05 60 72 08 00    	add    rax,0x87260
  4e686b:	48 89 c7             	mov    rdi,rax
  4e686e:	e8 e7 e6 00 00       	call   4f4f5a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bb4>
  4e6873:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4e6877:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  4e687b:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4e687f:	48 89 d6             	mov    rsi,rdx
  4e6882:	48 89 c7             	mov    rdi,rax
  4e6885:	e8 ea e6 00 00       	call   4f4f74 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bce>
  4e688a:	84 c0                	test   al,al
  4e688c:	74 1e                	je     4e68ac <_ZN12KNpcTemplateD1Ev@@Base+0xe102>
  4e688e:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4e6892:	48 89 c7             	mov    rdi,rax
  4e6895:	e8 fc e6 00 00       	call   4f4f96 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bf0>
  4e689a:	48 8b 50 04          	mov    rdx,QWORD PTR [rax+0x4]
  4e689e:	48 89 55 f0          	mov    QWORD PTR [rbp-0x10],rdx
  4e68a2:	48 8b 40 0c          	mov    rax,QWORD PTR [rax+0xc]
  4e68a6:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e68aa:	eb 10                	jmp    4e68bc <_ZN12KNpcTemplateD1Ev@@Base+0xe112>
  4e68ac:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4e68b0:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4e68b4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e68b8:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e68bc:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4e68c0:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4e68c4:	c9                   	leave
  4e68c5:	c3                   	ret
