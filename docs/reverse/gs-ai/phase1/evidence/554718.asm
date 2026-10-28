
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000554718:
  554718:	55                   	push   rbp
  554719:	48 89 e5             	mov    rbp,rsp
  55471c:	41 55                	push   r13
  55471e:	41 54                	push   r12
  554720:	53                   	push   rbx
  554721:	48 83 ec 18          	sub    rsp,0x18
  554725:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  554729:	bf d0 00 00 00       	mov    edi,0xd0
  55472e:	e8 cd 08 e0 00       	call   1355000
  554733:	48 89 c3             	mov    rbx,rax
  554736:	48 89 d8             	mov    rax,rbx
  554739:	48 89 c7             	mov    rdi,rax
  55473c:	e8 43 c5 00 00       	call   560c84
  554741:	eb 1c                	jmp    55475f
  554743:	41 89 d4             	mov    r12d,edx
  554746:	49 89 c5             	mov    r13,rax
  554749:	48 89 df             	mov    rdi,rbx
  55474c:	e8 6f fc df 00       	call   13543c0
  554751:	4c 89 e8             	mov    rax,r13
  554754:	49 63 d4             	movsxd rdx,r12d
  554757:	48 89 c7             	mov    rdi,rax
  55475a:	e8 c9 70 ef ff       	call   44b828
  55475f:	48 89 d8             	mov    rax,rbx
  554762:	48 89 c2             	mov    rdx,rax
  554765:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554769:	48 89 10             	mov    QWORD PTR [rax],rdx
  55476c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554770:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554773:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554776:	48 83 c0 18          	add    rax,0x18
  55477a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  55477d:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554781:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  554784:	ba 00 00 00 00       	mov    edx,0x0
  554789:	be 00 00 00 00       	mov    esi,0x0
  55478e:	48 89 cf             	mov    rdi,rcx
  554791:	ff d0                	call   rax
  554793:	bf 08 00 00 00       	mov    edi,0x8
  554798:	e8 63 08 e0 00       	call   1355000
  55479d:	48 89 c3             	mov    rbx,rax
  5547a0:	48 89 d8             	mov    rax,rbx
  5547a3:	48 89 c7             	mov    rdi,rax
  5547a6:	e8 37 66 00 00       	call   55ade2
  5547ab:	48 89 d8             	mov    rax,rbx
  5547ae:	48 89 c2             	mov    rdx,rax
  5547b1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5547b5:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  5547b9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5547bd:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  5547c1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5547c4:	48 83 c0 18          	add    rax,0x18
  5547c8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5547cb:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5547cf:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  5547d3:	ba 02 00 00 00       	mov    edx,0x2
  5547d8:	be 00 00 00 00       	mov    esi,0x0
  5547dd:	48 89 cf             	mov    rdi,rcx
  5547e0:	ff d0                	call   rax
  5547e2:	bf 08 00 00 00       	mov    edi,0x8
  5547e7:	e8 14 08 e0 00       	call   1355000
  5547ec:	48 89 c3             	mov    rbx,rax
  5547ef:	48 89 d8             	mov    rax,rbx
  5547f2:	48 89 c7             	mov    rdi,rax
  5547f5:	e8 14 66 00 00       	call   55ae0e
  5547fa:	48 89 d8             	mov    rax,rbx
  5547fd:	48 89 c2             	mov    rdx,rax
  554800:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554804:	48 89 50 60          	mov    QWORD PTR [rax+0x60],rdx
  554808:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  55480c:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  554810:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554813:	48 83 c0 18          	add    rax,0x18
  554817:	48 8b 00             	mov    rax,QWORD PTR [rax]
  55481a:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  55481e:	48 8b 4a 60          	mov    rcx,QWORD PTR [rdx+0x60]
  554822:	ba 0c 00 00 00       	mov    edx,0xc
  554827:	be 00 00 00 00       	mov    esi,0x0
  55482c:	48 89 cf             	mov    rdi,rcx
  55482f:	ff d0                	call   rax
  554831:	bf e0 00 00 00       	mov    edi,0xe0
  554836:	e8 c5 07 e0 00       	call   1355000
  55483b:	48 89 c3             	mov    rbx,rax
  55483e:	48 89 d8             	mov    rax,rbx
  554841:	48 89 c7             	mov    rdi,rax
  554844:	e8 ef 5b 30 00       	call   85a438
  554849:	eb 1c                	jmp    554867
  55484b:	41 89 d4             	mov    r12d,edx
  55484e:	49 89 c5             	mov    r13,rax
  554851:	48 89 df             	mov    rdi,rbx
  554854:	e8 67 fb df 00       	call   13543c0
  554859:	4c 89 e8             	mov    rax,r13
  55485c:	49 63 d4             	movsxd rdx,r12d
  55485f:	48 89 c7             	mov    rdi,rax
  554862:	e8 c1 6f ef ff       	call   44b828
  554867:	48 89 d8             	mov    rax,rbx
  55486a:	48 89 c2             	mov    rdx,rax
  55486d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554871:	48 89 50 58          	mov    QWORD PTR [rax+0x58],rdx
  554875:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554879:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  55487d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554880:	48 83 c0 18          	add    rax,0x18
  554884:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554887:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  55488b:	48 8b 4a 58          	mov    rcx,QWORD PTR [rdx+0x58]
  55488f:	ba 0b 00 00 00       	mov    edx,0xb
  554894:	be 00 00 00 00       	mov    esi,0x0
  554899:	48 89 cf             	mov    rdi,rcx
  55489c:	ff d0                	call   rax
  55489e:	bf d0 00 00 00       	mov    edi,0xd0
  5548a3:	e8 58 07 e0 00       	call   1355000
  5548a8:	48 89 c3             	mov    rbx,rax
  5548ab:	48 89 d8             	mov    rax,rbx
  5548ae:	48 89 c7             	mov    rdi,rax
  5548b1:	e8 aa a9 02 00       	call   57f260
  5548b6:	eb 1c                	jmp    5548d4
  5548b8:	41 89 d4             	mov    r12d,edx
  5548bb:	49 89 c5             	mov    r13,rax
  5548be:	48 89 df             	mov    rdi,rbx
  5548c1:	e8 fa fa df 00       	call   13543c0
  5548c6:	4c 89 e8             	mov    rax,r13
  5548c9:	49 63 d4             	movsxd rdx,r12d
  5548cc:	48 89 c7             	mov    rdi,rax
  5548cf:	e8 54 6f ef ff       	call   44b828
  5548d4:	48 89 d8             	mov    rax,rbx
  5548d7:	48 89 c2             	mov    rdx,rax
  5548da:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5548de:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  5548e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5548e6:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5548ea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5548ed:	48 83 c0 18          	add    rax,0x18
  5548f1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5548f4:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5548f8:	48 8b 4a 28          	mov    rcx,QWORD PTR [rdx+0x28]
  5548fc:	ba 05 00 00 00       	mov    edx,0x5
  554901:	be 00 00 00 00       	mov    esi,0x0
  554906:	48 89 cf             	mov    rdi,rcx
  554909:	ff d0                	call   rax
  55490b:	bf d0 00 00 00       	mov    edi,0xd0
  554910:	e8 eb 06 e0 00       	call   1355000
  554915:	48 89 c3             	mov    rbx,rax
  554918:	48 89 d8             	mov    rax,rbx
  55491b:	48 89 c7             	mov    rdi,rax
  55491e:	e8 9d 85 8a 00       	call   dfcec0
  554923:	eb 1c                	jmp    554941
  554925:	41 89 d4             	mov    r12d,edx
  554928:	49 89 c5             	mov    r13,rax
  55492b:	48 89 df             	mov    rdi,rbx
  55492e:	e8 8d fa df 00       	call   13543c0
  554933:	4c 89 e8             	mov    rax,r13
  554936:	49 63 d4             	movsxd rdx,r12d
  554939:	48 89 c7             	mov    rdi,rax
  55493c:	e8 e7 6e ef ff       	call   44b828
  554941:	48 89 d8             	mov    rax,rbx
  554944:	48 89 c2             	mov    rdx,rax
  554947:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  55494b:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  55494f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554953:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  554957:	48 8b 00             	mov    rax,QWORD PTR [rax]
  55495a:	48 83 c0 18          	add    rax,0x18
  55495e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554961:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554965:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  554969:	ba 03 00 00 00       	mov    edx,0x3
  55496e:	be 00 00 00 00       	mov    esi,0x0
  554973:	48 89 cf             	mov    rdi,rcx
  554976:	ff d0                	call   rax
  554978:	bf d0 00 00 00       	mov    edi,0xd0
  55497d:	e8 7e 06 e0 00       	call   1355000
  554982:	48 89 c3             	mov    rbx,rax
  554985:	48 89 d8             	mov    rax,rbx
  554988:	48 89 c7             	mov    rdi,rax
  55498b:	e8 8c e3 8a 00       	call   e02d1c
  554990:	eb 1c                	jmp    5549ae
  554992:	41 89 d4             	mov    r12d,edx
  554995:	49 89 c5             	mov    r13,rax
  554998:	48 89 df             	mov    rdi,rbx
  55499b:	e8 20 fa df 00       	call   13543c0
  5549a0:	4c 89 e8             	mov    rax,r13
  5549a3:	49 63 d4             	movsxd rdx,r12d
  5549a6:	48 89 c7             	mov    rdi,rax
  5549a9:	e8 7a 6e ef ff       	call   44b828
  5549ae:	48 89 d8             	mov    rax,rbx
  5549b1:	48 89 c2             	mov    rdx,rax
  5549b4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5549b8:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  5549bc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5549c0:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  5549c4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5549c7:	48 83 c0 18          	add    rax,0x18
  5549cb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5549ce:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5549d2:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  5549d6:	ba 01 00 00 00       	mov    edx,0x1
  5549db:	be 00 00 00 00       	mov    esi,0x0
  5549e0:	48 89 cf             	mov    rdi,rcx
  5549e3:	ff d0                	call   rax
  5549e5:	bf d0 00 00 00       	mov    edi,0xd0
  5549ea:	e8 11 06 e0 00       	call   1355000
  5549ef:	48 89 c3             	mov    rbx,rax
  5549f2:	48 89 d8             	mov    rax,rbx
  5549f5:	48 89 c7             	mov    rdi,rax
  5549f8:	e8 c3 eb 01 00       	call   5735c0
  5549fd:	eb 1c                	jmp    554a1b
  5549ff:	41 89 d4             	mov    r12d,edx
  554a02:	49 89 c5             	mov    r13,rax
  554a05:	48 89 df             	mov    rdi,rbx
  554a08:	e8 b3 f9 df 00       	call   13543c0
  554a0d:	4c 89 e8             	mov    rax,r13
  554a10:	49 63 d4             	movsxd rdx,r12d
  554a13:	48 89 c7             	mov    rdi,rax
  554a16:	e8 0d 6e ef ff       	call   44b828
  554a1b:	48 89 d8             	mov    rax,rbx
  554a1e:	48 89 c2             	mov    rdx,rax
  554a21:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554a25:	48 89 50 30          	mov    QWORD PTR [rax+0x30],rdx
  554a29:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554a2d:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  554a31:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554a34:	48 83 c0 18          	add    rax,0x18
  554a38:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554a3b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554a3f:	48 8b 4a 30          	mov    rcx,QWORD PTR [rdx+0x30]
  554a43:	ba 06 00 00 00       	mov    edx,0x6
  554a48:	be 00 00 00 00       	mov    esi,0x0
  554a4d:	48 89 cf             	mov    rdi,rcx
  554a50:	ff d0                	call   rax
  554a52:	bf d0 00 00 00       	mov    edi,0xd0
  554a57:	e8 a4 05 e0 00       	call   1355000
  554a5c:	48 89 c3             	mov    rbx,rax
  554a5f:	48 89 d8             	mov    rax,rbx
  554a62:	48 89 c7             	mov    rdi,rax
  554a65:	e8 3a 06 03 00       	call   5850a4
  554a6a:	eb 1c                	jmp    554a88
  554a6c:	41 89 d4             	mov    r12d,edx
  554a6f:	49 89 c5             	mov    r13,rax
  554a72:	48 89 df             	mov    rdi,rbx
  554a75:	e8 46 f9 df 00       	call   13543c0
  554a7a:	4c 89 e8             	mov    rax,r13
  554a7d:	49 63 d4             	movsxd rdx,r12d
  554a80:	48 89 c7             	mov    rdi,rax
  554a83:	e8 a0 6d ef ff       	call   44b828
  554a88:	48 89 d8             	mov    rax,rbx
  554a8b:	48 89 c2             	mov    rdx,rax
  554a8e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554a92:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  554a96:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554a9a:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  554a9e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554aa1:	48 83 c0 18          	add    rax,0x18
  554aa5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554aa8:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554aac:	48 8b 4a 20          	mov    rcx,QWORD PTR [rdx+0x20]
  554ab0:	ba 04 00 00 00       	mov    edx,0x4
  554ab5:	be 00 00 00 00       	mov    esi,0x0
  554aba:	48 89 cf             	mov    rdi,rcx
  554abd:	ff d0                	call   rax
  554abf:	bf d0 00 00 00       	mov    edi,0xd0
  554ac4:	e8 37 05 e0 00       	call   1355000
  554ac9:	48 89 c3             	mov    rbx,rax
  554acc:	48 89 d8             	mov    rax,rbx
  554acf:	48 89 c7             	mov    rdi,rax
  554ad2:	e8 2d 49 02 00       	call   579404
  554ad7:	eb 1c                	jmp    554af5
  554ad9:	41 89 d4             	mov    r12d,edx
  554adc:	49 89 c5             	mov    r13,rax
  554adf:	48 89 df             	mov    rdi,rbx
  554ae2:	e8 d9 f8 df 00       	call   13543c0
  554ae7:	4c 89 e8             	mov    rax,r13
  554aea:	49 63 d4             	movsxd rdx,r12d
  554aed:	48 89 c7             	mov    rdi,rax
  554af0:	e8 33 6d ef ff       	call   44b828
  554af5:	48 89 d8             	mov    rax,rbx
  554af8:	48 89 c2             	mov    rdx,rax
  554afb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554aff:	48 89 50 38          	mov    QWORD PTR [rax+0x38],rdx
  554b03:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554b07:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  554b0b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554b0e:	48 83 c0 18          	add    rax,0x18
  554b12:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554b15:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554b19:	48 8b 4a 38          	mov    rcx,QWORD PTR [rdx+0x38]
  554b1d:	ba 07 00 00 00       	mov    edx,0x7
  554b22:	be 00 00 00 00       	mov    esi,0x0
  554b27:	48 89 cf             	mov    rdi,rcx
  554b2a:	ff d0                	call   rax
  554b2c:	bf d0 00 00 00       	mov    edi,0xd0
  554b31:	e8 ca 04 e0 00       	call   1355000
  554b36:	48 89 c3             	mov    rbx,rax
  554b39:	48 89 d8             	mov    rax,rbx
  554b3c:	48 89 c7             	mov    rdi,rax
  554b3f:	e8 c0 8c 01 00       	call   56d804
  554b44:	eb 1c                	jmp    554b62
  554b46:	41 89 d4             	mov    r12d,edx
  554b49:	49 89 c5             	mov    r13,rax
  554b4c:	48 89 df             	mov    rdi,rbx
  554b4f:	e8 6c f8 df 00       	call   13543c0
  554b54:	4c 89 e8             	mov    rax,r13
  554b57:	49 63 d4             	movsxd rdx,r12d
  554b5a:	48 89 c7             	mov    rdi,rax
  554b5d:	e8 c6 6c ef ff       	call   44b828
  554b62:	48 89 d8             	mov    rax,rbx
  554b65:	48 89 c2             	mov    rdx,rax
  554b68:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554b6c:	48 89 50 40          	mov    QWORD PTR [rax+0x40],rdx
  554b70:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554b74:	48 8b 40 40          	mov    rax,QWORD PTR [rax+0x40]
  554b78:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554b7b:	48 83 c0 18          	add    rax,0x18
  554b7f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554b82:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554b86:	48 8b 4a 40          	mov    rcx,QWORD PTR [rdx+0x40]
  554b8a:	ba 08 00 00 00       	mov    edx,0x8
  554b8f:	be 00 00 00 00       	mov    esi,0x0
  554b94:	48 89 cf             	mov    rdi,rcx
  554b97:	ff d0                	call   rax
  554b99:	bf d0 00 00 00       	mov    edi,0xd0
  554b9e:	e8 5d 04 e0 00       	call   1355000
  554ba3:	48 89 c3             	mov    rbx,rax
  554ba6:	48 89 d8             	mov    rax,rbx
  554ba9:	48 89 c7             	mov    rdi,rax
  554bac:	e8 bf 1e 01 00       	call   566a70
  554bb1:	eb 1c                	jmp    554bcf
  554bb3:	41 89 d4             	mov    r12d,edx
  554bb6:	49 89 c5             	mov    r13,rax
  554bb9:	48 89 df             	mov    rdi,rbx
  554bbc:	e8 ff f7 df 00       	call   13543c0
  554bc1:	4c 89 e8             	mov    rax,r13
  554bc4:	49 63 d4             	movsxd rdx,r12d
  554bc7:	48 89 c7             	mov    rdi,rax
  554bca:	e8 59 6c ef ff       	call   44b828
  554bcf:	48 89 d8             	mov    rax,rbx
  554bd2:	48 89 c2             	mov    rdx,rax
  554bd5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554bd9:	48 89 50 48          	mov    QWORD PTR [rax+0x48],rdx
  554bdd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554be1:	48 8b 40 48          	mov    rax,QWORD PTR [rax+0x48]
  554be5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554be8:	48 83 c0 18          	add    rax,0x18
  554bec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554bef:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554bf3:	48 8b 4a 48          	mov    rcx,QWORD PTR [rdx+0x48]
  554bf7:	ba 09 00 00 00       	mov    edx,0x9
  554bfc:	be 00 00 00 00       	mov    esi,0x0
  554c01:	48 89 cf             	mov    rdi,rcx
  554c04:	ff d0                	call   rax
  554c06:	bf d0 00 00 00       	mov    edi,0xd0
  554c0b:	e8 f0 03 e0 00       	call   1355000
  554c10:	48 89 c3             	mov    rbx,rax
  554c13:	48 89 d8             	mov    rax,rbx
  554c16:	48 89 c7             	mov    rdi,rax
  554c19:	e8 e6 dc 2c 00       	call   822904
  554c1e:	eb 1c                	jmp    554c3c
  554c20:	41 89 d4             	mov    r12d,edx
  554c23:	49 89 c5             	mov    r13,rax
  554c26:	48 89 df             	mov    rdi,rbx
  554c29:	e8 92 f7 df 00       	call   13543c0
  554c2e:	4c 89 e8             	mov    rax,r13
  554c31:	49 63 d4             	movsxd rdx,r12d
  554c34:	48 89 c7             	mov    rdi,rax
  554c37:	e8 ec 6b ef ff       	call   44b828
  554c3c:	48 89 d8             	mov    rax,rbx
  554c3f:	48 89 c2             	mov    rdx,rax
  554c42:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554c46:	48 89 50 50          	mov    QWORD PTR [rax+0x50],rdx
  554c4a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554c4e:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  554c52:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554c55:	48 83 c0 18          	add    rax,0x18
  554c59:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554c5c:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554c60:	48 8b 4a 50          	mov    rcx,QWORD PTR [rdx+0x50]
  554c64:	ba 0a 00 00 00       	mov    edx,0xa
  554c69:	be 00 00 00 00       	mov    esi,0x0
  554c6e:	48 89 cf             	mov    rdi,rcx
  554c71:	ff d0                	call   rax
  554c73:	bf 08 00 00 00       	mov    edi,0x8
  554c78:	e8 83 03 e0 00       	call   1355000
  554c7d:	48 89 c3             	mov    rbx,rax
  554c80:	48 89 d8             	mov    rax,rbx
  554c83:	48 89 c7             	mov    rdi,rax
  554c86:	e8 af 61 00 00       	call   55ae3a
  554c8b:	48 89 d8             	mov    rax,rbx
  554c8e:	48 89 c2             	mov    rdx,rax
  554c91:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554c95:	48 89 50 68          	mov    QWORD PTR [rax+0x68],rdx
  554c99:	bf d0 00 00 00       	mov    edi,0xd0
  554c9e:	e8 5d 03 e0 00       	call   1355000
  554ca3:	48 89 c3             	mov    rbx,rax
  554ca6:	48 89 d8             	mov    rax,rbx
  554ca9:	48 89 c7             	mov    rdi,rax
  554cac:	e8 e7 67 04 00       	call   59b498
  554cb1:	eb 1c                	jmp    554ccf
  554cb3:	41 89 d4             	mov    r12d,edx
  554cb6:	49 89 c5             	mov    r13,rax
  554cb9:	48 89 df             	mov    rdi,rbx
  554cbc:	e8 ff f6 df 00       	call   13543c0
  554cc1:	4c 89 e8             	mov    rax,r13
  554cc4:	49 63 d4             	movsxd rdx,r12d
  554cc7:	48 89 c7             	mov    rdi,rax
  554cca:	e8 59 6b ef ff       	call   44b828
  554ccf:	48 89 d8             	mov    rax,rbx
  554cd2:	48 89 c2             	mov    rdx,rax
  554cd5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554cd9:	48 89 50 70          	mov    QWORD PTR [rax+0x70],rdx
  554cdd:	bf d0 00 00 00       	mov    edi,0xd0
  554ce2:	e8 19 03 e0 00       	call   1355000
  554ce7:	48 89 c3             	mov    rbx,rax
  554cea:	48 89 d8             	mov    rax,rbx
  554ced:	48 89 c7             	mov    rdi,rax
  554cf0:	e8 e1 69 04 00       	call   59b6d6
  554cf5:	eb 1c                	jmp    554d13
  554cf7:	41 89 d4             	mov    r12d,edx
  554cfa:	49 89 c5             	mov    r13,rax
  554cfd:	48 89 df             	mov    rdi,rbx
  554d00:	e8 bb f6 df 00       	call   13543c0
  554d05:	4c 89 e8             	mov    rax,r13
  554d08:	49 63 d4             	movsxd rdx,r12d
  554d0b:	48 89 c7             	mov    rdi,rax
  554d0e:	e8 15 6b ef ff       	call   44b828
  554d13:	48 89 d8             	mov    rax,rbx
  554d16:	48 89 c2             	mov    rdx,rax
  554d19:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554d1d:	48 89 50 78          	mov    QWORD PTR [rax+0x78],rdx
  554d21:	bf d0 00 00 00       	mov    edi,0xd0
  554d26:	e8 d5 02 e0 00       	call   1355000
  554d2b:	48 89 c3             	mov    rbx,rax
  554d2e:	48 89 d8             	mov    rax,rbx
  554d31:	48 89 c7             	mov    rdi,rax
  554d34:	e8 2d 61 00 00       	call   55ae66
  554d39:	eb 1c                	jmp    554d57
  554d3b:	41 89 d4             	mov    r12d,edx
  554d3e:	49 89 c5             	mov    r13,rax
  554d41:	48 89 df             	mov    rdi,rbx
  554d44:	e8 77 f6 df 00       	call   13543c0
  554d49:	4c 89 e8             	mov    rax,r13
  554d4c:	49 63 d4             	movsxd rdx,r12d
  554d4f:	48 89 c7             	mov    rdi,rax
  554d52:	e8 d1 6a ef ff       	call   44b828
  554d57:	48 89 d8             	mov    rax,rbx
  554d5a:	48 89 c2             	mov    rdx,rax
  554d5d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554d61:	48 89 90 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],rdx
  554d68:	bf d0 00 00 00       	mov    edi,0xd0
  554d6d:	e8 8e 02 e0 00       	call   1355000
  554d72:	48 89 c3             	mov    rbx,rax
  554d75:	48 89 d8             	mov    rax,rbx
  554d78:	48 89 c7             	mov    rdi,rax
  554d7b:	e8 86 20 01 00       	call   566e06
  554d80:	eb 1c                	jmp    554d9e
  554d82:	41 89 d4             	mov    r12d,edx
  554d85:	49 89 c5             	mov    r13,rax
  554d88:	48 89 df             	mov    rdi,rbx
  554d8b:	e8 30 f6 df 00       	call   13543c0
  554d90:	4c 89 e8             	mov    rax,r13
  554d93:	49 63 d4             	movsxd rdx,r12d
  554d96:	48 89 c7             	mov    rdi,rax
  554d99:	e8 8a 6a ef ff       	call   44b828
  554d9e:	48 89 d8             	mov    rax,rbx
  554da1:	48 89 c2             	mov    rdx,rax
  554da4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554da8:	48 89 90 88 00 00 00 	mov    QWORD PTR [rax+0x88],rdx
  554daf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554db3:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  554dba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554dbd:	48 83 c0 18          	add    rax,0x18
  554dc1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554dc4:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554dc8:	48 8b 8a 88 00 00 00 	mov    rcx,QWORD PTR [rdx+0x88]
  554dcf:	ba 11 00 00 00       	mov    edx,0x11
  554dd4:	be 00 00 00 00       	mov    esi,0x0
  554dd9:	48 89 cf             	mov    rdi,rcx
  554ddc:	ff d0                	call   rax
  554dde:	bf d0 00 00 00       	mov    edi,0xd0
  554de3:	e8 18 02 e0 00       	call   1355000
  554de8:	48 89 c3             	mov    rbx,rax
  554deb:	48 89 d8             	mov    rax,rbx
  554dee:	48 89 c7             	mov    rdi,rax
  554df1:	e8 3c 20 01 00       	call   566e32
  554df6:	eb 1c                	jmp    554e14
  554df8:	41 89 d4             	mov    r12d,edx
  554dfb:	49 89 c5             	mov    r13,rax
  554dfe:	48 89 df             	mov    rdi,rbx
  554e01:	e8 ba f5 df 00       	call   13543c0
  554e06:	4c 89 e8             	mov    rax,r13
  554e09:	49 63 d4             	movsxd rdx,r12d
  554e0c:	48 89 c7             	mov    rdi,rax
  554e0f:	e8 14 6a ef ff       	call   44b828
  554e14:	48 89 d8             	mov    rax,rbx
  554e17:	48 89 c2             	mov    rdx,rax
  554e1a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554e1e:	48 89 90 90 00 00 00 	mov    QWORD PTR [rax+0x90],rdx
  554e25:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554e29:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  554e30:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554e33:	48 83 c0 18          	add    rax,0x18
  554e37:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554e3a:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554e3e:	48 8b 8a 90 00 00 00 	mov    rcx,QWORD PTR [rdx+0x90]
  554e45:	ba 12 00 00 00       	mov    edx,0x12
  554e4a:	be 00 00 00 00       	mov    esi,0x0
  554e4f:	48 89 cf             	mov    rdi,rcx
  554e52:	ff d0                	call   rax
  554e54:	bf d0 00 00 00       	mov    edi,0xd0
  554e59:	e8 a2 01 e0 00       	call   1355000
  554e5e:	48 89 c3             	mov    rbx,rax
  554e61:	48 89 d8             	mov    rax,rbx
  554e64:	48 89 c7             	mov    rdi,rax
  554e67:	e8 40 20 01 00       	call   566eac
  554e6c:	eb 1c                	jmp    554e8a
  554e6e:	41 89 d4             	mov    r12d,edx
  554e71:	49 89 c5             	mov    r13,rax
  554e74:	48 89 df             	mov    rdi,rbx
  554e77:	e8 44 f5 df 00       	call   13543c0
  554e7c:	4c 89 e8             	mov    rax,r13
  554e7f:	49 63 d4             	movsxd rdx,r12d
  554e82:	48 89 c7             	mov    rdi,rax
  554e85:	e8 9e 69 ef ff       	call   44b828
  554e8a:	48 89 d8             	mov    rax,rbx
  554e8d:	48 89 c2             	mov    rdx,rax
  554e90:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554e94:	48 89 90 98 00 00 00 	mov    QWORD PTR [rax+0x98],rdx
  554e9b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554e9f:	48 8b 80 98 00 00 00 	mov    rax,QWORD PTR [rax+0x98]
  554ea6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554ea9:	48 83 c0 18          	add    rax,0x18
  554ead:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554eb0:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554eb4:	48 8b 8a 98 00 00 00 	mov    rcx,QWORD PTR [rdx+0x98]
  554ebb:	ba 13 00 00 00       	mov    edx,0x13
  554ec0:	be 00 00 00 00       	mov    esi,0x0
  554ec5:	48 89 cf             	mov    rdi,rcx
  554ec8:	ff d0                	call   rax
  554eca:	bf d0 00 00 00       	mov    edi,0xd0
  554ecf:	e8 2c 01 e0 00       	call   1355000
  554ed4:	48 89 c3             	mov    rbx,rax
  554ed7:	48 89 d8             	mov    rax,rbx
  554eda:	48 89 c7             	mov    rdi,rax
  554edd:	e8 f6 1f 01 00       	call   566ed8
  554ee2:	eb 1c                	jmp    554f00
  554ee4:	41 89 d4             	mov    r12d,edx
  554ee7:	49 89 c5             	mov    r13,rax
  554eea:	48 89 df             	mov    rdi,rbx
  554eed:	e8 ce f4 df 00       	call   13543c0
  554ef2:	4c 89 e8             	mov    rax,r13
  554ef5:	49 63 d4             	movsxd rdx,r12d
  554ef8:	48 89 c7             	mov    rdi,rax
  554efb:	e8 28 69 ef ff       	call   44b828
  554f00:	48 89 d8             	mov    rax,rbx
  554f03:	48 89 c2             	mov    rdx,rax
  554f06:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554f0a:	48 89 90 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],rdx
  554f11:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554f15:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  554f1c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554f1f:	48 83 c0 18          	add    rax,0x18
  554f23:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554f26:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554f2a:	48 8b 8a a0 00 00 00 	mov    rcx,QWORD PTR [rdx+0xa0]
  554f31:	ba 14 00 00 00       	mov    edx,0x14
  554f36:	be 00 00 00 00       	mov    esi,0x0
  554f3b:	48 89 cf             	mov    rdi,rcx
  554f3e:	ff d0                	call   rax
  554f40:	bf d8 00 00 00       	mov    edi,0xd8
  554f45:	e8 b6 00 e0 00       	call   1355000
  554f4a:	48 89 c3             	mov    rbx,rax
  554f4d:	48 89 d8             	mov    rax,rbx
  554f50:	48 89 c7             	mov    rdi,rax
  554f53:	e8 0c ce 04 00       	call   5a1d64
  554f58:	eb 1c                	jmp    554f76
  554f5a:	41 89 d4             	mov    r12d,edx
  554f5d:	49 89 c5             	mov    r13,rax
  554f60:	48 89 df             	mov    rdi,rbx
  554f63:	e8 58 f4 df 00       	call   13543c0
  554f68:	4c 89 e8             	mov    rax,r13
  554f6b:	49 63 d4             	movsxd rdx,r12d
  554f6e:	48 89 c7             	mov    rdi,rax
  554f71:	e8 b2 68 ef ff       	call   44b828
  554f76:	48 89 d8             	mov    rax,rbx
  554f79:	48 89 c2             	mov    rdx,rax
  554f7c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554f80:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  554f87:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554f8b:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  554f92:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554f95:	48 83 c0 18          	add    rax,0x18
  554f99:	48 8b 00             	mov    rax,QWORD PTR [rax]
  554f9c:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  554fa0:	48 8b 8a b0 00 00 00 	mov    rcx,QWORD PTR [rdx+0xb0]
  554fa7:	ba 16 00 00 00       	mov    edx,0x16
  554fac:	be 00 00 00 00       	mov    esi,0x0
  554fb1:	48 89 cf             	mov    rdi,rcx
  554fb4:	ff d0                	call   rax
  554fb6:	bf d0 00 00 00       	mov    edi,0xd0
  554fbb:	e8 40 00 e0 00       	call   1355000
  554fc0:	48 89 c3             	mov    rbx,rax
  554fc3:	48 89 d8             	mov    rax,rbx
  554fc6:	48 89 c7             	mov    rdi,rax
  554fc9:	e8 54 1f 01 00       	call   566f22
  554fce:	eb 1c                	jmp    554fec
  554fd0:	41 89 d4             	mov    r12d,edx
  554fd3:	49 89 c5             	mov    r13,rax
  554fd6:	48 89 df             	mov    rdi,rbx
  554fd9:	e8 e2 f3 df 00       	call   13543c0
  554fde:	4c 89 e8             	mov    rax,r13
  554fe1:	49 63 d4             	movsxd rdx,r12d
  554fe4:	48 89 c7             	mov    rdi,rax
  554fe7:	e8 3c 68 ef ff       	call   44b828
  554fec:	48 89 d8             	mov    rax,rbx
  554fef:	48 89 c2             	mov    rdx,rax
  554ff2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  554ff6:	48 89 90 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],rdx
  554ffd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  555001:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  555008:	48 8b 00             	mov    rax,QWORD PTR [rax]
  55500b:	48 83 c0 18          	add    rax,0x18
  55500f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  555012:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  555016:	48 8b 8a b8 00 00 00 	mov    rcx,QWORD PTR [rdx+0xb8]
  55501d:	ba 17 00 00 00       	mov    edx,0x17
  555022:	be 00 00 00 00       	mov    esi,0x0
  555027:	48 89 cf             	mov    rdi,rcx
  55502a:	ff d0                	call   rax
  55502c:	48 83 c4 18          	add    rsp,0x18
  555030:	5b                   	pop    rbx
  555031:	41 5c                	pop    r12
  555033:	41 5d                	pop    r13
  555035:	c9                   	leave
  555036:	c3                   	ret
